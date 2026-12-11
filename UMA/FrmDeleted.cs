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
            var title = kind == "farmer" ? "Recently deleted farmers" : "Recently deleted users";
            Text = title;
            Ui.StylePopup(this);
            ClientSize = new Size(700, 500);
            Ui.StyleGrid(_grid);

            var info = new Label
            {
                Text = "You can restore these for 30 days. After that they are removed.",
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(27, 4, 0, 0),
                ForeColor = Color.DimGray,
            };

            var restore = Ui.DialogButton("Restore", true);
            var close = Ui.DialogButton("Close", false);
            var purge = Ui.DangerButton("Delete permanently", 170);
            close.DialogResult = DialogResult.Cancel;
            // Delete permanently lines up with the table's left edge, Close and Restore with its right edge
            restore.Margin = Padding.Empty;
            close.Margin = new Padding(0, 0, 7, 0);

            var right = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
            };
            right.Controls.Add(close);
            right.Controls.Add(restore);
            purge.Dock = DockStyle.Left;

            var bar = new Panel { Dock = DockStyle.Bottom, Height = 77, Padding = new Padding(31, 14, 31, 16) };
            bar.Controls.Add(right);
            bar.Controls.Add(purge);

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(31, 4, 31, 8) };
            body.Controls.Add(_grid);

            // The table area is added first so the title, text and button bar take their edges before it fills the rest
            Controls.Add(body);
            Controls.Add(bar);
            Controls.Add(info);
            Controls.Add(Ui.TitlePanel(title));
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