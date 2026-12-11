using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using UMA.Core;

namespace UMA
{
    public partial class ucDashboard : UserControl
    {
        public ucDashboard()
        {
            InitializeComponent();
            dataGridViewRecentStockActivity.ReadOnly = true;
            dataGridViewRecentStockActivity.AllowUserToAddRows = false;

            txtSearch.Text = "";
            txtSearch.PlaceholderText = "Search..";
            txtSearch.TextChanged += (_, _) => Filter();

            var menu = new ContextMenuStrip();
            menu.Items.Add("Stock In", null, async (_, _) => await NewMovement(new FrmStockIn()));
            menu.Items.Add("Stock Out", null, async (_, _) => await NewMovement(new FrmStockOut()));
            btnNewMovement.Click += (_, _) => menu.Show(btnNewMovement, new Point(0, btnNewMovement.Height));
            Disposed += (_, _) => menu.Dispose();


            // Colored text so the status is easy to spot
            dataGridViewRecentStockActivity.CellFormatting += (_, e) =>
            {
                if (e.ColumnIndex != 1) return;
                e.CellStyle!.ForeColor = $"{e.Value}" switch
                {
                    "Spoiling" => Color.Firebrick,
                    "Sell soon" => Color.Chocolate,
                    "Fresh" or "In" => Color.Green,
                    "Out" => Color.Red,
                    _ => Color.Black
                };
            };

            // Calendar: pick a date to see that day and the 7 days ending on it
            dateTimePickerDashboard.Value = DateTime.Today;
            dateTimePickerDashboard.MaxDate = DateTime.Today;
            dateTimePickerDashboard.ValueChanged += async (_, _) => await Reload();

            Load += async (_, _) => await Reload();
            SizeChanged += (_, _) => LayoutDashboard();
            LayoutDashboard();
        }

        private void LayoutDashboard()
        {
            if (IsDisposed || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;

            const int margin = 20;
            const int gap = 8;
            const int top = 80;
            const int topHeight = 280; // Extra room so the fourth vegetable and third farmer are not clipped.

            int contentWidth = Math.Max(600, ClientSize.Width - margin * 2);
            int spoilageWidth = (int)(contentWidth * 0.40);
            int stockWidth = (int)(contentWidth * 0.35);
            int farmersWidth = contentWidth - spoilageWidth - stockWidth - gap * 2;

            // Keep all three summary cards within the available width.
            if (farmersWidth < 220)
            {
                farmersWidth = 220;
                stockWidth = Math.Max(300, contentWidth - spoilageWidth - farmersWidth - gap * 2);
            }

            pnlSpoilage.SetBounds(margin, top, spoilageWidth, topHeight);
            pnlStockPerVegetable.SetBounds(margin + spoilageWidth + gap, top, stockWidth, topHeight);
            pnlTopFarmers.SetBounds(margin + spoilageWidth + gap + stockWidth + gap, top, farmersWidth, topHeight);

            // Spoilage card: keep the large value, kg text and alert strip on separate rows.
            int spoilageInnerWidth = Math.Max(180, pnlSpoilage.Panel.ClientSize.Width - 16);
            label4.Location = new Point(8, 8);
            lblPriceLoss.Font = new Font("Segoe UI Black", 39F, FontStyle.Bold, GraphicsUnit.Point);
            lblPriceLoss.Location = new Point(8, 48);
            lblPriceLoss.AutoSize = true;
            lblKgLoss.Location = new Point(11, 132);
            btnUrgentAction.SetBounds(8, topHeight - 55, spoilageInnerWidth, 34);
            btnUrgentAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Stock card: fit four vegetable rows and the footer inside the taller panel.
            int stockInnerWidth = Math.Max(160, pnlStockPerVegetable.Panel.ClientSize.Width - 30);
            int barWidth = stockInnerWidth;
            int[] labelY = { 54, 100, 146, 192 };
            int[] barY = { 76, 122, 168, 214 };
            Label[] vegLabels = { lblVegetable1, lblVegetable2, lblVegetable3, lblVegetable4 };
            System.Windows.Forms.ProgressBar[] bars = { pbar1, pbar2, pbar3, pbar4 };
            for (int i = 0; i < vegLabels.Length; i++)
            {
                vegLabels[i].Location = new Point(15, labelY[i]);
                bars[i].SetBounds(15, barY[i], barWidth, 10);
            }
            lblKgActive.Location = new Point(Math.Max(170, pnlStockPerVegetable.Panel.ClientSize.Width - lblKgActive.Width - 12), 17);
            lblVegetableInBay.Location = new Point(10, topHeight - 34);
            lblInventory.Location = new Point(Math.Max(120, pnlStockPerVegetable.Panel.ClientSize.Width - lblInventory.Width - 12), topHeight - 34);

            // Farmer card: three evenly spaced rows with a visible footer.
            int farmerInnerWidth = Math.Max(180, pnlTopFarmers.Panel.ClientSize.Width - 16);
            label14.SetBounds(8, 6, Math.Max(150, farmerInnerWidth - 8), 28);
            label14.AutoSize = false;
            label14.AutoEllipsis = true;
            label14.Font = new Font("Segoe UI Black", 12.5F, FontStyle.Bold);

            Krypton.Toolkit.KryptonGroup[] farmerCards = { kryptonGroup1, kryptonGroup2, kryptonGroup3 };
            Label[] farmerNames = { lblTop1Farmer, lblTop2Farmer, lblTop3Farmer };
            Label[] farmerAddresses = { lblTop1FarmerAddress, lblTop2FarmerAddress, lblTop3FarmerAddress };
            Label[] farmerKgs = { lblTop1FarmerKG, lblTop2FarmerKG, lblTop3FarmerKG };
            int textWidth = Math.Max(90, farmerInnerWidth - 130);

            for (int i = 0; i < farmerCards.Length; i++)
            {
                var name = farmerNames[i];
                var address = farmerAddresses[i];
                name.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                address.Font = new Font("Segoe UI", 9F);
                name.AutoSize = address.AutoSize = false;
                name.AutoEllipsis = address.AutoEllipsis = true;
                name.SetBounds(28, 4, textWidth, name.Font.Height + 2);
                address.SetBounds(28, name.Bottom, textWidth, address.Font.Height + 2);

                // The card is as tall as its two lines of text, so nothing gets cut
                int cardHeight = address.Bottom + 8;
                farmerCards[i].SetBounds(8, 40 + i * (cardHeight + 6), farmerInnerWidth, cardHeight);
                farmerKgs[i].Location = new Point(Math.Max(110, farmerCards[i].Panel.ClientSize.Width - farmerKgs[i].Width - 10), 10);
            }

            lblTotalDeliveries.Location = new Point(10, topHeight - 34);
            lblAllActive.Location = new Point(Math.Max(110, pnlTopFarmers.Panel.ClientSize.Width - lblAllActive.Width - 12), topHeight - 34);

            // Recent activity fills the remaining client area.
            int activityTop = top + topHeight + 16;
            int activityHeight = Math.Max(150, ClientSize.Height - activityTop - margin);
            pnlRecentActivity.SetBounds(margin, activityTop, contentWidth, activityHeight);
            dataGridViewRecentStockActivity.SetBounds(
                8, 49,
                Math.Max(100, pnlRecentActivity.Panel.ClientSize.Width - 16),
                Math.Max(80, pnlRecentActivity.Panel.ClientSize.Height - 58));

            // Keep the search/date/action controls aligned to the right edge.
            int right = ClientSize.Width - margin;
            btnNewMovement.SetBounds(right - 150, 28, 150, 30);
            dateTimePickerDashboard.SetBounds(right - 150 - 8 - 142, 28, 142, 30);
            txtSearch.SetBounds(Math.Max(300, right - 150 - 8 - 142 - 8 - 210), 28, 210, 30);
        }

        private void progressBar2_Click(object sender, EventArgs e) { }

        private async Task NewMovement(Form form)
        {
            using (form)
                if (form.ShowDialog(FindForm()) == DialogResult.OK) await Reload();
        }

        // Shows only the recent activity rows that contain the search text
        private void Filter()
        {
            var g = dataGridViewRecentStockActivity;
            g.CurrentCell = null;
            foreach (DataGridViewRow row in g.Rows)
                row.Visible = row.Cells.Cast<DataGridViewCell>()
                    .Any(c => $"{c.Value}".Contains(txtSearch.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private async Task Reload()
        {
            try
            {
                using var db = Db.Open();
                await Logic.SyncAlerts(db);
                var day = DateOnly.FromDateTime(dateTimePickerDashboard.Value);
                var weekStart = day.AddDays(-6);

                var rejects = await db.Rejects.AsNoTracking().Include(r => r.StockIn)
                    .Where(r => r.DateRecorded >= weekStart && r.DateRecorded <= day).ToListAsync();
                lblKgLoss.Text = $"{rejects.Sum(r => r.QuantityKg):0.##} kg";
                lblPriceLoss.Text = $"{rejects.Sum(r => r.QuantityKg * r.StockIn.PricePerKg):N0}";
                btnUrgentAction.Text = $"• {await db.Alerts.CountAsync(a => a.Status == "Open")} open alerts";

                var stock = await Logic.StockPerVeg(db);
                var vegLabels = new[] { lblVegetable1, lblVegetable2, lblVegetable3, lblVegetable4 };
                // Each bar compares a vegetable with the one that has the most stock
                var bars = new[] { pbar1, pbar2, pbar3, pbar4 };
                var most = stock.Count == 0 ? 0 : stock.Max(s => s.Kg);
                for (var i = 0; i < vegLabels.Length; i++)
                {
                    vegLabels[i].Text = i < stock.Count ? $"{stock[i].Name}: {stock[i].Kg:0.##} kg" : "-";
                    bars[i].Maximum = 100;
                    bars[i].Value = i < stock.Count && most > 0 ? (int)Math.Clamp(stock[i].Kg / most * 100, 0, 100) : 0;
                }
                lblKgActive.Text = $"{stock.Sum(s => s.Kg):0.##} KG ACTIVE";
                lblVegetableInBay.Text = $"{stock.Count} Vegetable in bay";

                var ins = await db.StockIns.AsNoTracking().Include(s => s.Vegetable).Include(s => s.Farmer).ToListAsync();
                var outs = await db.StockOuts.AsNoTracking().Include(o => o.Vegetable).ToListAsync();

                var top = ins.Where(s => s.DateReceived >= weekStart && s.DateReceived <= day).GroupBy(s => s.FarmerId)
                    .Select(g => (g.First().Farmer, Kg: g.Sum(s => s.QuantityKg)))
                    .OrderByDescending(x => x.Kg).Take(3).ToList();
                var cards = new[] {
                    (lblTop1Farmer, lblTop1FarmerAddress, lblTop1FarmerKG),
                    (lblTop2Farmer, lblTop2FarmerAddress, lblTop2FarmerKG),
                    (lblTop3Farmer, lblTop3FarmerAddress, lblTop3FarmerKG) };
                for (var i = 0; i < 3; i++)
                {
                    var has = i < top.Count;
                    cards[i].Item1.Text = has ? top[i].Farmer.Name : "-";
                    cards[i].Item2.Text = has ? top[i].Farmer.FarmLocation : "";
                    cards[i].Item3.Text = has ? $"{top[i].Kg:0.##} KG" : "";
                }
                lblTotalDeliveries.Text = $"Batches this week: {ins.Count(s => s.DateReceived >= weekStart && s.DateReceived <= day)}";

                dataGridViewRecentStockActivity.Rows.Clear();
                var activity = ins.Select(s => (s.Vegetable.Name, Type: "In", Kg: s.QuantityKg, Date: s.DateReceived))
                    .Concat(outs.Select(o => (o.Vegetable.Name, Type: "Out", Kg: o.QuantityKg, Date: o.DateSold)))
                    .Where(a => day >= Logic.Today() || a.Date == day)
                    .OrderByDescending(a => a.Date).Take(100);
                foreach (var a in activity)
                    dataGridViewRecentStockActivity.Rows.Add(a.Name, a.Type, $"{a.Kg:0.##} kg", a.Date.ToString("MMM d"));
                Filter();
                LayoutDashboard();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }
    }
}