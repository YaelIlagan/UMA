using UMA.Core;

namespace UMA
{
    // History page: stock-in and sales records. Built in code, so it has no Designer file.
    public class ucHistory : UserControl
    {
        private static readonly string[] Ranges = { "This week", "This month", "Last 30 days", "All time" };

        private HistoryData _data = new(new List<StockInRow>(), new List<SaleRow>());

        private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
        private readonly DataGridView _inGrid = Ui.Grid("Date", "Vegetable", "Farmer", "Kg", "Grade", "Price/kg", "Total cost");
        private readonly DataGridView _saleGrid = Ui.Grid("Date", "Vegetable", "Buyer", "Handled by", "Kg", "Price/kg", "Total");
        private readonly TextBox _search = new() { PlaceholderText = "Search history...", Width = 200 };
        private readonly ComboBox _range = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
        private readonly ComboBox _veg = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
        private readonly ComboBox _person = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
        private readonly Label _summary = new() { Dock = DockStyle.Top, Height = 34, Padding = new Padding(14, 8, 0, 0), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
        private readonly Label _note = new() { AutoSize = true, Margin = new Padding(16, 8, 0, 0) };
        private readonly Button _delete = Ui.Btn("Delete selected", Ui.Red);

        public ucHistory()
        {
            BackColor = Ui.Cream;

            var inPage = new TabPage("Stock-in");
            inPage.Controls.Add(_inGrid);
            var salePage = new TabPage("Sales");
            salePage.Controls.Add(_saleGrid);
            _tabs.TabPages.Add(inPage);
            _tabs.TabPages.Add(salePage);

            _range.Items.AddRange(Ranges.Cast<object>().ToArray());
            _range.SelectedIndex = 2;                       // Last 30 days, like the website

            var stockIn = Ui.Btn("Stock In", Ui.Green, 110);
            var stockOut = Ui.Btn("Stock Out", Ui.Green, 110);
            var reset = Ui.Btn("Reset filters", null, 110);
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(12) };
            top.Controls.AddRange(new Control[] { Ui.Title("History"), _search, _range, _veg, _person, reset, stockIn, stockOut });

            var log = new Button { Text = "Activity log", AutoSize = true };
            log.Click += (_, _) =>
            {
                using var form = new FrmActivityLog();
                form.ShowDialog(FindForm());
            };
            top.Controls.Add(log);

            var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(12, 8, 12, 8) };
            bottom.Controls.AddRange(new Control[] { _delete, _note });

            // The table area is added first so the bars take their edges before it fills the rest
            Controls.Add(_tabs);
            Controls.Add(bottom);
            Controls.Add(_summary);
            Controls.Add(top);
            Ui.Polish(this);

            _search.TextChanged += (_, _) => Render();
            _range.SelectedIndexChanged += (_, _) => Render();
            _veg.SelectedIndexChanged += (_, _) => Render();
            _person.SelectedIndexChanged += (_, _) => Render();
            _tabs.SelectedIndexChanged += (_, _) => { RefreshFilters(); Render(); };
            _inGrid.SelectionChanged += (_, _) => UpdateButtons();
            _saleGrid.SelectionChanged += (_, _) => UpdateButtons();

            reset.Click += (_, _) =>
            {
                _search.Clear();
                _range.SelectedIndex = 2;
                if (_veg.Items.Count > 0) _veg.SelectedIndex = 0;
                if (_person.Items.Count > 0) _person.SelectedIndex = 0;
            };
            stockIn.Click += async (_, _) => await OpenForm(new FrmStockIn());
            stockOut.Click += async (_, _) => await OpenForm(new FrmStockOut());
            _delete.Click += async (_, _) => await DeleteSelected();

            Load += async (_, _) => await Reload();
        }

        private bool OnStockIn => _tabs.SelectedIndex == 0;
        private DataGridView CurrentGrid => OnStockIn ? _inGrid : _saleGrid;

        private static string Peso(double n) => "₱" + (Math.Round(n, 2) % 1 == 0 ? n.ToString("N0") : n.ToString("N2"));
        private static string Kg(double n) => n.ToString("N1") + " kg";
        private static string Day(DateOnly d) => d.ToString("MMM d, yyyy");

        private async Task Reload()
        {
            try
            {
                var data = await HistoryService.Load();
                if (IsDisposed) return;
                _data = data;
                RefreshFilters();
                Render();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private async Task OpenForm(Form form)
        {
            using (form)
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK) await Reload();
            }
        }

        // Keeps the chosen filter when the list is loaded again
        private static void FillFilter(ComboBox box, string all, IEnumerable<string> values)
        {
            var keep = box.SelectedItem as string;
            box.Items.Clear();
            box.Items.Add(all);
            foreach (var value in values.Distinct().OrderBy(v => v)) box.Items.Add(value);
            box.SelectedItem = keep;
            if (box.SelectedIndex < 0) box.SelectedIndex = 0;
        }

        private void RefreshFilters()
        {
            FillFilter(_veg, "All vegetables", _data.StockIn.Select(r => r.Veg).Concat(_data.Sales.Select(r => r.Veg)));
            if (OnStockIn) FillFilter(_person, "All farmers", _data.StockIn.Select(r => r.Farmer));
            else FillFilter(_person, "All buyers", _data.Sales.Select(r => r.Buyer));
        }

        private void Render()
        {
            var today = Logic.Today();
            bool InRange(DateOnly d) => _range.SelectedIndex switch
            {
                0 => d >= today.AddDays(-6),
                1 => d.Year == today.Year && d.Month == today.Month,
                2 => d >= today.AddDays(-29),
                _ => true,
            };

            var q = _search.Text.Trim();
            var veg = _veg.SelectedIndex > 0 ? _veg.SelectedItem as string : null;
            var who = _person.SelectedIndex > 0 ? _person.SelectedItem as string : null;
            var period = _range.SelectedIndex >= 0 ? Ranges[_range.SelectedIndex] : "";
            bool Matches(string text) => q.Length == 0 || text.Contains(q, StringComparison.OrdinalIgnoreCase);

            if (OnStockIn)
            {
                var list = _data.StockIn.Where(r => InRange(r.Date) && (veg == null || r.Veg == veg) && (who == null || r.Farmer == who)
                    && Matches($"{Day(r.Date)} {r.Date:yyyy-MM-dd} {r.Veg} {r.Farmer} {r.Grade}")).ToList();

                _inGrid.Rows.Clear();
                foreach (var r in list)
                    Ui.AddRow(_inGrid, r.Id, Day(r.Date), r.Veg, r.Farmer, Kg(r.Kg), "Grade " + r.Grade, Peso(r.Price), Peso(r.Total));
                Ui.RightAlign(_inGrid, 3, 5, 6);

                var top = list.GroupBy(r => r.Farmer).OrderByDescending(g => g.Sum(r => r.Kg)).FirstOrDefault();
                _summary.Text = $"{period}:  Total cost {Peso(list.Sum(r => r.Total))}  ·  {Kg(list.Sum(r => r.Kg))} received  ·  "
                    + $"{list.Count} deliveries  ·  Top farmer: {(top == null ? "-" : top.Key)}";
                _note.Text = "A batch that was already sold can't be deleted. Delete the sale first.";
            }
            else
            {
                var list = _data.Sales.Where(r => InRange(r.Date) && (veg == null || r.Veg == veg) && (who == null || r.Buyer == who)
                    && Matches($"{Day(r.Date)} {r.Date:yyyy-MM-dd} {r.Veg} {r.Buyer} {r.By}")).ToList();

                _saleGrid.Rows.Clear();
                foreach (var r in list)
                    Ui.AddRow(_saleGrid, r.Id, Day(r.Date), r.Veg, r.Buyer, r.By, Kg(r.Kg), Peso(r.Price), Peso(r.Total));
                Ui.RightAlign(_saleGrid, 4, 5, 6);

                var best = list.GroupBy(r => r.Veg).OrderByDescending(g => g.Sum(r => r.Kg)).FirstOrDefault();
                _summary.Text = $"{period}:  Total sales {Peso(list.Sum(r => r.Total))}  ·  {Kg(list.Sum(r => r.Kg))} sold  ·  "
                    + $"{list.Count} sales  ·  Best seller: {(best == null ? "-" : best.Key)}";
                _note.Text = "Wrong entry? Delete it and add the correct one.";
            }
            UpdateButtons();
        }

        private void UpdateButtons() => _delete.Enabled = CurrentGrid.CurrentRow?.Tag is int;

        private async Task DeleteSelected()
        {
            var row = CurrentGrid.CurrentRow;
            if (row?.Tag is not int id) { Ui.Error("Select a record first."); return; }
            if (!Ui.Confirm($"Delete this record ({row.Cells[0].Value}, {row.Cells[1].Value})?")) return;

            try
            {
                var error = OnStockIn ? await HistoryService.DeleteStockInAsync(id) : await HistoryService.DeleteSaleAsync(id);
                if (error != null) Ui.Error(error);
                await Reload();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }
    }
}