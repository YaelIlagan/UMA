using UMA.Core;

namespace UMA
{
    // Built in code, so it has no Designer file. Same look as the other pop-ups (Ui.BuildForm).
    internal sealed class FrmReject : Form
    {
        private readonly ComboBox _batch = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox _kg = new();
        private readonly TextBox _reason = new() { MaxLength = 200 };
        private readonly Button _save;

        public FrmReject()
        {
            _save = Ui.BuildForm(this, "Log Reject",
                ("Batch (oldest first)", _batch),
                ("Reject weight (kg)", _kg),
                ("Reason", _reason));

            _save.Enabled = false;      // until the batches are loaded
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