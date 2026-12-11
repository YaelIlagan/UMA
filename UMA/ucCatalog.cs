using UMA.Core;

namespace UMA
{
    // Catalog page: vegetables and buyers. Built in code, so it has no Designer file.
    public class ucCatalog : UserControl
    {
        private CatalogData _data = new(new List<VegetableRow>(), new List<BuyerRow>());

        private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
        private readonly DataGridView _vegGrid = Ui.Grid("Name", "Category", "Shelf life", "Status");
        private readonly DataGridView _buyerGrid = Ui.Grid("Name", "Type", "Contact", "Status");
        private readonly TextBox _search = new() { PlaceholderText = "Search catalog...", Width = 220 };
        private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
        private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230 };
        private readonly Label _summary = new() { AutoSize = true, Margin = new Padding(16, 8, 0, 0) };
        private readonly Button _edit = Ui.Btn("Edit");
        private readonly Button _delete = Ui.Btn("Delete", Ui.Red);

        public ucCatalog()
        {
            BackColor = Ui.Cream;

            var vegPage = new TabPage("Vegetables");
            vegPage.Controls.Add(_vegGrid);
            var buyerPage = new TabPage("Buyers");
            buyerPage.Controls.Add(_buyerGrid);
            _tabs.TabPages.Add(vegPage);
            _tabs.TabPages.Add(buyerPage);

            var addVeg = Ui.Btn("Add Vegetable", Ui.Green);
            var addBuyer = Ui.Btn("Add Buyer", Ui.Green);
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(12) };
            top.Controls.AddRange(new Control[] { Ui.Title("Catalog"), _search, _category, _type, addVeg, addBuyer });

            var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(12, 8, 12, 8) };
            bottom.Controls.AddRange(new Control[] { _edit, _delete, _summary });

            // The table area is added first so the top and bottom bars take their edges before it fills the rest
            Controls.Add(_tabs);
            Controls.Add(bottom);
            Controls.Add(top);
            Ui.Polish(this);
            _vegGrid.CellFormatting += (_, e) =>
            {
                if ($"{e.Value}" == "In use") e.CellStyle!.ForeColor = Color.Green;
                else if ($"{e.Value}" == "Not used yet") e.CellStyle!.ForeColor = Color.Chocolate;
            };

            _search.TextChanged += (_, _) => Render();
            _category.SelectedIndexChanged += (_, _) => Render();
            _type.SelectedIndexChanged += (_, _) => Render();
            _tabs.SelectedIndexChanged += (_, _) => Render();
            _vegGrid.SelectionChanged += (_, _) => UpdateButtons();
            _buyerGrid.SelectionChanged += (_, _) => UpdateButtons();

            addVeg.Click += async (_, _) => await OpenVegetable(null);
            addBuyer.Click += async (_, _) => await OpenBuyer(null);
            _edit.Click += async (_, _) => await EditSelected();
            _delete.Click += async (_, _) => await DeleteSelected();

            Load += async (_, _) => await Reload();
        }

        private bool OnVegetables => _tabs.SelectedIndex == 0;

        private async Task Reload()
        {
            try
            {
                var data = await CatalogService.Load();
                if (IsDisposed) return;
                _data = data;
                FillFilter(_category, "All categories", _data.Vegetables.Select(v => v.Category));
                FillFilter(_type, "All buyer types", _data.Buyers.Select(b => b.Type));
                Render();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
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

        private void Render()
        {
            _category.Visible = OnVegetables;
            _type.Visible = !OnVegetables;
            var q = _search.Text.Trim();

            if (OnVegetables)
            {
                var category = _category.SelectedIndex > 0 ? _category.SelectedItem as string : null;
                var list = _data.Vegetables.Where(v => (category == null || v.Category == category)
                    && (q.Length == 0 || $"{v.Name} {v.Category} {v.ShelfLifeDays}".Contains(q, StringComparison.OrdinalIgnoreCase))).ToList();

                _vegGrid.Rows.Clear();
                foreach (var v in list)
                    Ui.AddRow(_vegGrid, v.Id, v.Name, v.Category, v.ShelfLifeDays + (v.ShelfLifeDays == 1 ? " day" : " days"),
                        v.InUse ? "In use" : "Not used yet");
                _summary.Text = $"{list.Count} vegetable{(list.Count == 1 ? "" : "s")} · {list.Count(v => v.InUse)} in use";
            }
            else
            {
                var type = _type.SelectedIndex > 0 ? _type.SelectedItem as string : null;
                var list = _data.Buyers.Where(b => (type == null || b.Type == type)
                    && (q.Length == 0 || $"{b.Name} {b.Type} {b.Contact}".Contains(q, StringComparison.OrdinalIgnoreCase))).ToList();

                _buyerGrid.Rows.Clear();
                foreach (var b in list)
                    Ui.AddRow(_buyerGrid, b.Id, b.Name, b.Type, b.Contact, b.InUse ? "With sales" : "No sales yet");
                _summary.Text = $"{list.Count} buyer{(list.Count == 1 ? "" : "s")} · {list.Count(b => b.InUse)} with sales";
            }
            UpdateButtons();
        }

        // Delete is greyed out when the item already has records
        private void UpdateButtons()
        {
            var grid = OnVegetables ? _vegGrid : _buyerGrid;
            var id = grid.CurrentRow?.Tag as int?;
            _edit.Enabled = id != null;
            _delete.Enabled = id != null && !(OnVegetables
                ? _data.Vegetables.Any(v => v.Id == id && v.InUse)
                : _data.Buyers.Any(b => b.Id == id && b.InUse));
        }

        private async Task OpenVegetable(VegetableRow? row)
        {
            using var form = new FrmVegetable(row);
            if (form.ShowDialog(FindForm()) == DialogResult.OK) await Reload();
        }

        private async Task OpenBuyer(BuyerRow? row)
        {
            using var form = new FrmBuyer(row);
            if (form.ShowDialog(FindForm()) == DialogResult.OK) await Reload();
        }

        private async Task EditSelected()
        {
            if (OnVegetables)
            {
                if (_vegGrid.CurrentRow?.Tag is not int id) { Ui.Error("Select a vegetable first."); return; }
                await OpenVegetable(_data.Vegetables.FirstOrDefault(v => v.Id == id));
            }
            else
            {
                if (_buyerGrid.CurrentRow?.Tag is not int id) { Ui.Error("Select a buyer first."); return; }
                await OpenBuyer(_data.Buyers.FirstOrDefault(b => b.Id == id));
            }
        }

        private async Task DeleteSelected()
        {
            var grid = OnVegetables ? _vegGrid : _buyerGrid;
            if (grid.CurrentRow?.Tag is not int id) { Ui.Error("Select a record first."); return; }
            if (!Ui.Confirm($"Delete {grid.CurrentRow.Cells[0].Value}?")) return;

            try
            {
                var error = OnVegetables ? await CatalogService.DeleteVegetableAsync(id) : await CatalogService.DeleteBuyerAsync(id);
                if (error != null) Ui.Error(error);
                await Reload();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }
    }
}