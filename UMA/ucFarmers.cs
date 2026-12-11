using Microsoft.EntityFrameworkCore;
using UMA.Core;

namespace UMA
{
    public partial class ucFarmers : UserControl
    {
        public ucFarmers()
        {
            InitializeComponent();
            btnUrgentAction.Visible = false; // leftover red button on the ranking card
            var g = dataGridViewRecentStockActivity;
            g.ReadOnly = true; g.AllowUserToAddRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            txtSearch.Text = ""; txtSearch.PlaceholderText = "Search..";
            txtSearch.TextChanged += (_, _) => Filter();
            btnNewMovement.Click += async (_, _) => await OpenFarmer(null);
            button1.Click += async (_, _) =>
            {
                if (g.CurrentRow?.Tag is int id) await OpenFarmer(id);
                else Ui.Error("Select a farmer first.");
            };
            button2.Click += async (_, _) => await Delete();

            // "Recently deleted" button, placed to the left of "Delete Farmer"
            var recent = new Button
            {
                Text = "Recently deleted",
                Size = button2.Size,
                Location = new Point(button2.Left - button2.Width - 8, button2.Top),
                Anchor = button2.Anchor,
                Font = button2.Font,
            };
            button2.Parent!.Controls.Add(recent);
            recent.Click += async (_, _) =>
            {
                using var form = new FrmDeleted("farmer");
                form.ShowDialog(FindForm());
                await Reload();
            };
            Load += async (_, _) => await Reload();
            SizeChanged += (_, _) => AlignCards();
        }

        private async Task Reload()
        {
            try
            {
                using var db = Db.Open();
                var farmers = await db.Farmers.AsNoTracking().Where(f => f.DeletedAt == null)
                    .OrderByDescending(f => f.ReliabilityRating).ToListAsync();
                var ins = await db.StockIns.AsNoTracking().Include(s => s.Vegetable).ToListAsync();

                var g = dataGridViewRecentStockActivity;
                g.Rows.Clear();
                var rows = farmers.Select(f =>
                {
                    var mine = ins.Where(s => s.FarmerId == f.FarmerId).ToList();
                    var veg = string.Join(", ", mine.Select(s => s.Vegetable.Name).Distinct());
                    var usual = mine.Count == 0 ? "-" : $"{mine.Average(s => s.QuantityKg):0} KG";
                    var i = g.Rows.Add(f.Name, veg, usual, f.ContactNumber);
                    g.Rows[i].Tag = f.FarmerId;
                    return (f, veg, usual);
                }).ToList();

                var ranks = new[] { (label3, label5), (label7, label6), (label9, label8) }
                    .OrderBy(p => p.Item1.PointToScreen(Point.Empty).Y)
                    .ThenBy(p => p.Item1.PointToScreen(Point.Empty).X).ToArray();
                var cards = new[] {
                    (lblFarmer1, lblVegetableScheduleFarmer1, lblFarmerSchedule1, lblTop1FarmerKG),
                    (lblFarmer2, lblVegetableScheduleFarmer2, lblFarmerSchedule2, label13),
                    (lblFarmer3, lblVegetableScheduleFarmer3, lblFarmerSchedule3, label17) };
                for (var i = 0; i < 3; i++)
                {
                    var has = i < rows.Count;
                    ranks[i].Item1.Text = has ? rows[i].f.Name : "-";
                    foreach (var bar in ranks[i].Item1.Parent!.Controls.OfType<ProgressBar>())
                        bar.Value = has ? Math.Clamp((int)rows[i].f.ReliabilityRating, 0, 100) : 0;
                    ranks[i].Item2.Text = has ? $"({rows[i].f.FarmLocation})" : "";
                    cards[i].Item1.Text = has ? rows[i].f.Name : "-";
                    cards[i].Item2.Text = has ? rows[i].veg : "";
                    cards[i].Item3.Text = has ? rows[i].f.HarvestSchedule : "";
                    cards[i].Item4.Text = has ? rows[i].usual : "";
                }
                Filter();
                AlignCards();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        // Places the labels one after another so they never overlap
        private void AlignCards()
        {
            foreach (var (name, place) in new[] { (label3, label5), (label7, label6), (label9, label8) })
            {
                name.AutoSize = place.AutoSize = true;
                place.Location = new Point(name.Right + 8, name.Top);
            }

            foreach (var (name, veg, time, kg) in new[] {
                (lblFarmer1, lblVegetableScheduleFarmer1, lblFarmerSchedule1, lblTop1FarmerKG),
                (lblFarmer2, lblVegetableScheduleFarmer2, lblFarmerSchedule2, label13),
                (lblFarmer3, lblVegetableScheduleFarmer3, lblFarmerSchedule3, label17) })
            {
                var card = name.Parent!;
                name.AutoSize = time.AutoSize = kg.AutoSize = true;
                name.Location = new Point(14, 8);
                kg.Location = new Point(name.Right + 12, name.Top);
                time.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                time.Location = new Point(card.Width - time.Width - 16, (card.Height - time.Height) / 2);
                veg.AutoSize = false;
                veg.AutoEllipsis = true;
                veg.SetBounds(14, name.Bottom + 2, Math.Max(80, time.Left - 26), veg.Font.Height + 2);
            }

            var g = dataGridViewRecentStockActivity;
            g.Width = g.Parent!.ClientSize.Width - g.Left * 2;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task OpenFarmer(int? id)
        {
            using var form = new FrmFarmer(id);
            if (form.ShowDialog(this) == DialogResult.OK) await Reload();
        }

        private void Filter()
        {
            var g = dataGridViewRecentStockActivity;
            g.CurrentCell = null;
            foreach (DataGridViewRow row in g.Rows)
                row.Visible = row.Cells.Cast<DataGridViewCell>()
                    .Any(c => $"{c.Value}".Contains(txtSearch.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private async Task Delete()
        {
            var row = dataGridViewRecentStockActivity.CurrentRow;
            if (row?.Tag is not int id) { Ui.Error("Select a farmer first."); return; }
            if (!Ui.Confirm($"Delete {row.Cells[0].Value}?")) return;
            try
            {
                using var db = Db.Open();
                var farmer = await db.Farmers.FindAsync(id);
                if (farmer != null) { farmer.DeletedAt = Logic.Now(); await db.SaveChangesAsync(); }
                await Reload();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }
    }
}