using UMA.Core;

namespace UMA
{
    // Built in code, so it has no Designer file
    internal sealed class FrmReject : Form
    {
        private readonly ComboBox _batch = new() { Width = 330, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox _kg = new() { Width = 330 };
        private readonly TextBox _reason = new() { Width = 330, MaxLength = 200 };
        private readonly Button _save = new() { Text = "Save", Size = new Size(100, 35), Enabled = false };

        public FrmReject()
        {
            Text = "Log Reject";
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            var cancel = new Button { Text = "Cancel", Size = new Size(100, 35), DialogResult = DialogResult.Cancel };
            var buttons = new FlowLayoutPanel { AutoSize = true };
            buttons.Controls.AddRange(new Control[] { _save, cancel });

            var layout = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, Padding = new Padding(20) };
            layout.Controls.AddRange(new Control[]
            {
                new Label { Text = "Batch (oldest first)", AutoSize = true }, _batch,
                new Label { Text = "Reject weight (kg)", AutoSize = true }, _kg,
                new Label { Text = "Reason", AutoSize = true }, _reason,
                buttons,
            });
            Controls.Add(layout);

            CancelButton = cancel;
            _save.Click += Save;
            Load += LoadBatches;
        }

        private async void LoadBatches(object? sender, EventArgs e)
        {
            try
            {
                var data = await InventoryService.Load();
                Ui.Fill(_batch, data.Fifo.OrderByDescending(b => b.Age).ThenBy(b => b.Id)
                    .Select(b => new Option(b.Id, $"{b.Veg} · {b.Farmer} · {Math.Round(b.Left, 1)} kg left")));
                _save.Enabled = true;
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private void InitializeComponent()
        {

        }

        private async void Save(object? sender, EventArgs e)
        {
            if (!Ui.Confirm("Is everything correct? This will be saved.")) return;

            _save.Enabled = false;
            try
            {
                var error = await InventoryService.RejectAsync(Ui.SelectedId(_batch), _kg.Text, _reason.Text);
                if (error != null) Ui.Error(error);
                else DialogResult = DialogResult.OK;
            }
            catch (Exception) { Ui.Error("Could not save. Please check your input and try again."); }
            finally { _save.Enabled = true; }
        }
    }
}
