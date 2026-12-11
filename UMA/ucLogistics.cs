using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using UMA.Core;


namespace UMA
{
    public partial class ucLogistics : UserControl
    {
        private readonly Font _linkFont;
        private readonly Button _btnEditPickup;

        public ucLogistics()
        {
            InitializeComponent();
            // These two labels had no function
            label19.Visible = label20.Visible = false;

            // On-time record: bars, line and totals use the full width of the card
            var onTime = pnlStockPerVegetable.Panel;
            void FitOnTime()
            {
                var right = onTime.ClientSize.Width - 20;
                var left = pbar1.Left;
                foreach (var bar in new[] { pbar1, pbar2, pbar3, pbar4 }) bar.Width = right - left;
                foreach (var percent in new[] { lblPercentage1, lblPercentage2, lblPercentage3, lblPercentage4 })
                {
                    percent.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    percent.Left = right - percent.Width;
                }
                label2.SetBounds(left, label2.Top, right - left, 1);
                label5.Anchor = lbltargetdata.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                label5.Location = new Point(left, label2.Top + 12);
                lbltargetdata.Location = new Point(right - lbltargetdata.Width, label2.Top + 12);
            }
            onTime.Resize += (_, _) => FitOnTime();
            lbltargetdata.SizeChanged += (_, _) => FitOnTime();
            lblPercentage1.SizeChanged += (_, _) => FitOnTime();
            Load += (_, _) => FitOnTime();

            _linkFont = new Font(Font, FontStyle.Underline);
            Disposed += (_, _) => _linkFont.Dispose();

            HideLeftovers();
            SetUpGrid();

            // Only the Admin schedules pick-ups
            btnNewPickup.Visible = Session.IsAdmin;
            btnNewPickup.Click += async (_, _) =>
            {
                using var form = new FrmNewPickup();
                if (form.ShowDialog(FindForm()) == DialogResult.OK) await Reload();
            };

            // "Edit Pickup" is made here in code, so the design file does not change. Same look as New Pickup, but outlined.
            _btnEditPickup = new Button
            {
                Text = "Edit Pickup",
                Size = btnNewPickup.Size,
                Location = new Point(btnNewPickup.Left - btnNewPickup.Width - 10, btnNewPickup.Top),
                Anchor = btnNewPickup.Anchor,
                Font = btnNewPickup.Font,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(22, 101, 52),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                Visible = Session.IsAdmin,
            };
            _btnEditPickup.FlatAppearance.BorderColor = Color.FromArgb(22, 101, 52);
            _btnEditPickup.FlatAppearance.BorderSize = 1;
            _btnEditPickup.Click += EditSelected;
            Controls.Add(_btnEditPickup);
            _btnEditPickup.BringToFront();

            Load += async (_, _) => await Reload();
        }

        // Opens the selected pick-up in the form. Only pick-ups that have not arrived yet can be edited.
        private async void EditSelected(object? sender, EventArgs e)
        {
            var grid = dataGridViewDispatchSchedule;
            if (grid.SelectedRows.Count == 0 || grid.SelectedRows[0].Tag is not RunRow run)
            {
                Ui.Error("Click a pick-up in the list first, then click Edit Pickup.");
                return;
            }
            if (run.Actual != null)
            {
                Ui.Error("This pick-up is already completed, so it can't be edited.");
                return;
            }

            using var form = new FrmNewPickup(run.Id);
            if (form.ShowDialog(FindForm()) == DialogResult.OK) await Reload();
        }

        // Controls copied from other pages that have nothing to do with Logistics
        private void HideLeftovers()
        {
            foreach (var c in new Control[]
            {
                lblVegetableStatus1, lblVegetableStatus2, lblVegetableStatus3, lblVegetableStatus4, lblVegetableStatus5,
                lbl43, lblAllActive, label6, label13, label17, lblFarmerSchedule2, lblFarmerSchedule3, btnUrgentAction,
            })
                c.Visible = false;
        }

        private void SetUpGrid()
        {
            var grid = dataGridViewDispatchSchedule;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Farmer column takes the free space and wraps, because it also shows the vegetable and the trip
            time.Width = 75;
            status.Width = 100;
            action.Width = 105;
            vehicleDriver.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            vehicleDriver.Width = 150;
            farmer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            grid.CellClick += GridCellClick;
        }

        private async Task Reload()
        {
            try
            {
                var data = await LogisticsService.Load();
                if (!IsDisposed) Display(data);
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private async void GridCellClick(object? sender, DataGridViewCellEventArgs e)
        {
            var grid = dataGridViewDispatchSchedule;
            if (e.RowIndex < 0 || e.ColumnIndex != grid.Columns["action"]!.Index) return;
            if (grid.Rows[e.RowIndex].Tag is not RunRow { Actual: null } run) return;   // already completed
            if (!Ui.Confirm($"Mark the pick-up from {run.Farmer} as arrived?")) return;

            try
            {
                var error = await LogisticsService.MarkArrivedAsync(run.Id);
                if (error != null) Ui.Error(error);
                await Reload();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private void Display(LogisticsData data)
        {
            ShowRuns(data.Today);
            ShowAreas(data);
            ShowDelayed(data);
        }

        private static void RightAlign(Control c, int margin) =>
            c.Left = c.Parent!.ClientSize.Width - c.Width - margin;

        // ---------- Today's dispatch schedule ----------
        private void ShowRuns(List<RunRow> runs)
        {
            var grid = dataGridViewDispatchSchedule;
            grid.Rows.Clear();

            foreach (var r in runs)
            {
                var lines = new List<string> { $"{r.Farmer} ({r.Location})" };
                if (r.Vegetable != null)
                {
                    var trip = r.TravelDays is int days
                        ? (days == 0 ? " · same-day trip" : $" · {days} day{(days == 1 ? "" : "s")} trip")
                        : "";
                    lines.Add(r.Vegetable + trip);
                }
                if (r.Risk == "Will spoil") lines.Add("⚠ Will spoil on the way");
                else if (r.Risk == "Risky") lines.Add("⚠ Risky trip");
                if (!string.IsNullOrEmpty(r.Destination))
                {
                    var time = r.Minutes is int m ? " · " + LogisticsService.DurationText(m).Replace("Approximately ", "~") : "";
                    var distance = r.Km is decimal km ? $" ({km:0.#} km)" : "";
                    lines.Add("Deliver to: " + r.Destination + time + distance);
                }

                var index = grid.Rows.Add(
                    r.Scheduled.ToString("h:mm tt", CultureInfo.InvariantCulture),
                    "● " + r.Status,
                    r.Actual != null ? "✓ Completed" : "Mark arrived",
                    string.Join("\n", lines),
                    $"{r.Vehicle} ({r.Driver.Split(' ')[0]})");

                var row = grid.Rows[index];
                row.Tag = r;
                if (r.Status == "Delayed") row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 240);
                row.Cells["status"].Style.ForeColor =
                    r.Status == "On time" ? Color.SeaGreen : r.Status == "Delayed" ? Color.Firebrick : Color.Gray;

                var actionCell = row.Cells["action"];
                if (r.Actual != null) actionCell.Style.ForeColor = Color.SeaGreen;
                else
                {
                    actionCell.Style.ForeColor = Color.RoyalBlue;      // looks like a link
                    actionCell.Style.Font = _linkFont;
                }
            }
            grid.ClearSelection();

            var vehicles = runs.Select(r => r.Vehicle).Distinct().ToList();
            lblActiveDriverVehicle.Text = $"• Active Driver: {runs.FirstOrDefault()?.Driver ?? "—"} • Vehicles: " +
                                          (vehicles.Count > 0 ? string.Join(", ", vehicles) : "—");

            var next = runs.FirstOrDefault(r => r.Actual == null);
            var count = $"{runs.Count} run{(runs.Count == 1 ? "" : "s")} today";
            lblRunsToday.Text = runs.Count == 0 ? "No runs today"
                : next != null ? $"{count} · Next: {next.Scheduled.ToString("h:mm tt", CultureInfo.InvariantCulture)}"
                : $"{count} · all completed";
            RightAlign(lblRunsToday, 14);
        }

        // ---------- On-time record (last 30 days) ----------
        private void ShowAreas(LogisticsData data)
        {
            var names = new[] { lblOnTimeRecord1, lblOnTimeRecord2, lblOnTimeRecord3, lblOnTimeRecord4 };
            var bars = new[] { pbar1, pbar2, pbar3, pbar4 };
            var percents = new[] { lblPercentage1, lblPercentage2, lblPercentage3, lblPercentage4 };
            var notes = new[] { lblTarget1, lblTarget2, lblTarget3, lblTarget4 };

            for (var i = 0; i < names.Length; i++)
            {
                var used = i < data.Areas.Count;
                bars[i].Visible = percents[i].Visible = notes[i].Visible = used;
                names[i].Visible = used || i == 0;     // the first slot shows a message when there is no data
                if (!used)
                {
                    if (i == 0) names[i].Text = "No completed pick-ups yet (30 days).";
                    continue;
                }

                var a = data.Areas[i];
                names[i].Text = a.Location;
                bars[i].Value = Math.Clamp(a.Percent, 0, 100);
                percents[i].Text = a.Percent + "%";
                percents[i].ForeColor = a.Percent >= 90 ? Color.SeaGreen : a.Percent >= 80 ? Color.DarkOrange : Color.Firebrick;
                RightAlign(percents[i], 20);
                notes[i].Text = $"{a.OnTime} of {a.Total} trips on time";
            }

            lbltargetdata.Text = data.Areas.Count > 0 ? $"{data.Health:0.#}% On Time" : "No data yet";
            RightAlign(lbltargetdata, 20);
        }

        // ---------- Delayed this week ----------
        private void ShowDelayed(LogisticsData data)
        {
            lblDelayedTrips.Text = $"{data.Delayed.Count} Trip{(data.Delayed.Count == 1 ? "" : "s")}";
            lblDelayedTripsScheduledRuns.Text = $"Across {data.RunsThisWeek} scheduled runs";

            (Control Group, Label Title, Label Place)[] slots =
            {
                (kryptonGroup2, lblDelayedTripsIncident1, lblDelayedTripsIncidentLocation1),
                (kryptonGroup3, lblDelayedTripsIncident, lblDelayedTripsIncidentLocation2),
            };

            for (var i = 0; i < slots.Length; i++)
            {
                var (group, title, place) = slots[i];
                if (i < data.Delayed.Count)
                {
                    var d = data.Delayed[i];
                    group.Visible = true;
                    title.Text = "Late pick-up: " + d.Farmer;
                    place.Text = d.Location + " • " + (d.MinutesLate is int late ? "+" + late + " min" : "not yet picked up");
                }
                else if (i == 0)
                {
                    group.Visible = true;
                    title.Text = "No delayed trips this week.";
                    place.Text = "";
                }
                else group.Visible = false;
            }
        }
    }
}