using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using UMA.Core;
using Microsoft.EntityFrameworkCore;

namespace UMA
{
    public partial class ucAlerts : UserControl
    {
        public ucAlerts()
        {
            InitializeComponent();
            var g = dataGridViewRecentStockActivity;
            g.ReadOnly = true; g.AllowUserToAddRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            button1.Click += async (_, _) => await MarkHandled();
            MakeReadable();
            SizeChanged += (_, _) => Arrange();
            Load += async (_, _) => { Arrange(); await Reload(); Arrange(); };
        }

        // Bigger, clearer text for the whole page
        private void MakeReadable()
        {
            Enlarge(this);
            foreach (var details in new[] { label3, label7, label11 })
                details.Font = new Font("Segoe UI", 12F);

            var g = dataGridViewRecentStockActivity;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            g.RowTemplate.Height = 34;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            button1.Text = "Mark Handled";
            button1.AutoSize = false;
            button1.Padding = Padding.Empty;
            button1.TextAlign = ContentAlignment.MiddleCenter;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        // Any label smaller than 10.5 is raised to 10.5
        private static void Enlarge(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child is Label && child.Font.SizeInPoints < 10.5F)
                    child.Font = new Font(child.Font.FontFamily, 10.5F, child.Font.Style);
                Enlarge(child);
            }
        }

        // Table fills the red card; the button and total line up with its right edge
        private void Arrange()
        {
            var g = dataGridViewRecentStockActivity;
            g.Width = g.Parent!.ClientSize.Width - g.Left * 2;
            button1.Anchor = lblTotalRiskKg.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            button1.Size = new Size(150, 38);
            button1.Location = new Point(g.Right - button1.Width, Math.Max(4, g.Top - button1.Height - 12));
            lblTotalRiskKg.Left = g.Right - lblTotalRiskKg.Width;
        }

        private async Task Reload()
        {
            try
            {
                using var db = Db.Open();
                await Logic.SyncAlerts(db);
                var batches = (await Logic.Batches(db)).ToDictionary(b => b.Id);
                var open = (await db.Alerts.AsNoTracking().Where(a => a.Status == "Open").ToListAsync())
                    .Where(a => batches.ContainsKey(a.StockInId))
                    .OrderByDescending(a => a.AlertType, StringComparer.Ordinal).ThenBy(a => a.AlertId).ToList();

                var g = dataGridViewRecentStockActivity;
                g.Rows.Clear();
                foreach (var a in open)
                {
                    var b = batches[a.StockInId];
                    var i = g.Rows.Add(b.Veg, a.AlertType, $"{b.Left:0.##} kg", a.DateGenerated.ToString("MMM d"));
                    g.Rows[i].Tag = a.AlertId;
                }
                lblTotalRiskKg.Text = $"Total At Risk: {open.Sum(a => batches[a.StockInId].Left):0.##} kg";

                var low = (await Logic.StockPerVeg(db)).Where(v => v.Kg < Logic.LowKg).OrderBy(v => v.Kg);
                label3.Text = string.Join("\n", low.Take(4).Select(v => $"{v.Name}: {v.Kg:0.##} kg"));

                var now = Logic.Now();
                var trips = await db.Deliveries.AsNoTracking().Include(d => d.Farmer).Include(d => d.Vegetable)
                    .Where(d => d.ActualTime == null && d.ScheduledTime >= now.Date)
                    .OrderBy(d => d.ScheduledTime).ToListAsync();
                var next = trips.Where(d => d.ScheduledTime >= now).Take(2).ToList();
                label7.Text = string.Join("\n", next.Select(d => $"{d.Farmer.Name}: {d.ScheduledTime:MMM d, h:mm tt}"));
                label13.Text = $"{next.Count} SCHEDULED";
                label11.Text = string.Join("\n", trips.Where(d => d.SpoilRisk != null).Take(4)
                    .Select(d => $"{d.Farmer.Name} ({d.Vegetable!.Name}): {d.SpoilRisk}"));
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private async Task MarkHandled()
        {
            if (dataGridViewRecentStockActivity.CurrentRow?.Tag is not int id) { Ui.Error("Select an alert first."); return; }
            try
            {
                using var db = Db.Open();
                var alert = await db.Alerts.FindAsync(id);
                if (alert != null) { alert.Status = "Resolved"; await db.SaveChangesAsync(); }
                await Reload();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }
    }
}