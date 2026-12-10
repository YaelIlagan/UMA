using UMA.Core;

namespace UMA
{
    public partial class ucInventory : UserControl
    {
        private readonly ToolTip _tips = new();

        public ucInventory()
        {
            InitializeComponent();

            var grid = dataGridViewRecentStockActivity;
            grid.AutoGenerateColumns = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AddButtons();
            Load += async (_, _) => await Reload();
            Disposed += (_, _) => _tips.Dispose();
        }

        private void AddButtons()
        {
            var bar = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Size = new Size(420, 44),
                Location = new Point(Width - 443, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
            };
            bar.Controls.Add(MakeButton("Stock In", () => new FrmStockIn()));
            bar.Controls.Add(MakeButton("Stock Out", () => new FrmStockOut()));
            if (Session.IsAdmin) bar.Controls.Add(MakeButton("Log Reject", () => new FrmReject()));
            Controls.Add(bar);
            bar.BringToFront();
        }

        private Button MakeButton(string text, Func<Form> create)
        {
            var button = new Button { Text = text, Size = new Size(120, 36) };
            button.Click += async (_, _) =>
            {
                using var form = create();
                if (form.ShowDialog(FindForm()) == DialogResult.OK) await Reload();
            };
            return button;
        }

        private async Task Reload()
        {
            try
            {
                var data = await InventoryService.Load();
                if (!IsDisposed) Display(data);
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private void Display(InventoryData data)
        {
            var grid = dataGridViewRecentStockActivity;
            grid.Rows.Clear();
            foreach (var b in data.Fifo)
            {
                var age = b.Age == 0 ? "Today" : b.Age + (b.Age == 1 ? " day" : " days");
                grid.Rows.Add(b.Veg, b.Farmer, $"{Math.Round(b.Left, 1)} kg", age, b.Status);
            }

            var total = data.Stock.Sum(s => s.Kg);
            label10.Text = $"✓ {data.Fifo.Count} batches • {total:N1} kg on the floor";
            lblTotalRiskKg.Text = $"Total At Risk: {data.Fifo.Where(b => b.Status != "Fresh").Sum(b => b.Left):N1} kg";
            lbl43.Text = $"Total: {total:N1} kg";
            lblAllActive.Text = data.Stock.Count > 5 ? $"Top 5 of {data.Stock.Count}" : "All Active";

            var names = new[] { lblVegetable1, lblVegetable2, lblVegetable3, lblVegetable4, lblVegetable5 };
            var bars = new[] { pbar1, pbar2, pbar3, pbar4, pbar5 };
            var floors = new[] { lblVegetableOnFloor1, lblVegetableOnFloor2, lblVegetableOnFloor3, lblVegetableOnFloor4, lblVegetableOnFloor5 };
            var states = new[] { lblVegetableStatus1, lblVegetableStatus2, lblVegetableStatus3, lblVegetableStatus4, lblVegetableStatus5 };
            var max = data.Stock.Count == 0 ? 1 : Math.Max(1, data.Stock.Max(s => s.Kg));

            for (var i = 0; i < names.Length; i++)
            {
                var used = i < data.Stock.Count;
                names[i].Visible = bars[i].Visible = floors[i].Visible = states[i].Visible = used;
                if (!used) continue;

                var s = data.Stock[i];
                var low = s.Kg < Logic.LowKg;
                names[i].Text = $"{s.Name} - {Math.Round(s.Kg, 1)} kg";
                bars[i].Value = Math.Clamp((int)(s.Kg / max * 100), 0, 100);
                floors[i].Text = $"{s.Batches} batch{(s.Batches == 1 ? "" : "es")} on the floor";
                states[i].Text = low ? "Low Reserve" : "Available";
                states[i].ForeColor = low ? Color.Firebrick : Color.SeaGreen;
            }

            var rejected = data.Rejects.Sum(r => r.Kg);
            var rate = data.ReceivedToday > 0 ? rejected / data.ReceivedToday * 100 : 0;
            var lines = data.Rejects.Select(r => $"{r.Veg}: {Math.Round(r.Kg, 1)} kg - {r.Reason}").ToList();
            lblPriceLoss.Text = $"{Math.Round(rejected, 1)} kg";
            lblKgLoss.AutoSize = true;
            lblKgLoss.MaximumSize = new Size(340, 0);
            lblKgLoss.Text = lines.Count == 0
                ? "No reject records today"
                : $"{rate:N1}% scrap rate\n" + string.Join("\n", lines.Take(2));
            _tips.SetToolTip(lblKgLoss, string.Join("\n", lines));
        }

    }
}
