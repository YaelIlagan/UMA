using UMA.Core;

namespace UMA
{
    // "Recently deleted" list for farmers or users: restore, or delete for good. Built in code.
    internal sealed partial class FrmDeleted : Form
    {
        private readonly string _kind;          // "farmer" or "staff"
        private readonly DataGridView _grid = Ui.Grid("Name", "Details", "Days left");

        public FrmDeleted(string kind)
        {
            _kind = kind;
            Text = kind == "farmer" ? "Recently deleted farmers" : "Recently deleted users";
            Size = new Size(640, 420);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;

            var info = new Label
            {
                Text = "You can restore these for 30 days. After that they are removed.",
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(8, 8, 0, 0),
            };

            var restore = Ui.Btn("Restore", Ui.Green);
            var purge = Ui.Btn("Delete permanently", Ui.Red, 170);
            var close = Ui.Btn("Close");
            close.DialogResult = DialogResult.Cancel;
            var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(8, 8, 0, 0) };
            bar.Controls.AddRange(new Control[] { restore, purge, close });

            // The table is added first so the label and button bar take their edges before it fills the rest
            Controls.Add(_grid);
            Controls.Add(bar);
            Controls.Add(info);
            CancelButton = close;

            restore.Click += async (_, _) => await Act(false);
            purge.Click += async (_, _) => await Act(true);
            Load += async (_, _) => await Reload();
        }

        private async Task Reload()
        {
            try
            {
                var rows = await UsersService.Deleted(_kind);
                if (IsDisposed) return;
                _grid.Rows.Clear();
                foreach (var r in rows) Ui.AddRow(_grid, r.Id, r.Name, r.Detail, r.DaysLeft + (r.DaysLeft == 1 ? " day" : " days"));
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private async Task Act(bool forGood)
        {
            var row = _grid.CurrentRow;
            if (row?.Tag is not int id) { Ui.Error("Select a record first."); return; }
            var name = $"{row.Cells[0].Value}";
            if (forGood && !Ui.Confirm($"Delete {name} permanently? This can't be restored.")) return;

            try
            {
                var error = forGood ? await UsersService.DeleteForGoodAsync(_kind, id) : await UsersService.RestoreAsync(_kind, id);
                if (error != null) Ui.Error(error);
                await Reload();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }
    }
}