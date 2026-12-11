using UMA.Core;

namespace UMA
{
    // Users page: people, their access level and PIN status.
    public class ucUsers : UserControl
    {
        private List<UserRow> _users = new();

        private readonly DataGridView _grid = Ui.Grid("Name", "Role", "Access", "Contact", "PIN");
        private readonly Label _count = new() { AutoSize = true, Margin = new Padding(0, 10, 24, 0) };
        private readonly Label _tiers = new() { Dock = DockStyle.Bottom, Height = 70, Padding = new Padding(14, 8, 14, 0) };
        private readonly Button _edit = Ui.Btn("Edit User");
        private readonly Button _delete = Ui.Btn("Delete User", Ui.Red);
        private readonly Button _deleted = Ui.Btn("Recently deleted", null, 170);

        public ucUsers()
        {
            BackColor = Ui.Cream;

            var add = Ui.Btn("Add User", Ui.Green);
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(12) };
            top.Controls.AddRange(new Control[] { Ui.Title("Users"), _count, add, _edit, _delete, _deleted });

            // The table is added first so the bars take their edges before it fills the rest
            Controls.Add(_grid);
            Controls.Add(_tiers);
            Controls.Add(top);

            add.Click += async (_, _) => await OpenUser(null);
            _edit.Click += async (_, _) => await EditSelected();
            _delete.Click += async (_, _) => await DeleteSelected();
            _deleted.Click += async (_, _) =>
            {
                using var form = new FrmDeleted("staff");
                form.ShowDialog(FindForm());
                await Reload();
            };
            _grid.SelectionChanged += (_, _) => _edit.Enabled = _delete.Enabled = _grid.CurrentRow?.Tag is int;

            Load += async (_, _) => await Reload();
        }

        private async Task Reload()
        {
            try
            {
                var users = await UsersService.Load();
                var deleted = await UsersService.Deleted("staff");
                if (IsDisposed) return;
                _users = users;

                _grid.Rows.Clear();
                foreach (var u in users)
                    Ui.AddRow(_grid, u.Id, u.Name, u.Job, u.IsAdmin ? "ADMIN" : "STAFF", u.Contact,
                        !u.HasPin ? "No PIN" : u.Locked ? "Locked" : "OK");

                var admins = users.Count(u => u.IsAdmin);
                _count.Text = $"● {users.Count} registered";
                _deleted.Text = deleted.Count > 0 ? $"Recently deleted ({deleted.Count})" : "Recently deleted";
                _tiers.Text = $"Admin: full access to inventory, prices, farmers, users and reports. Assigned to {admins} member{(admins == 1 ? "" : "s")}.\n"
                    + $"Staff: stock-in, stock-out and pick-up status only. Assigned to {users.Count - admins} member{(users.Count - admins == 1 ? "" : "s")}.";
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private async Task OpenUser(UserRow? row)
        {
            using var form = new FrmUser(row);
            if (form.ShowDialog(FindForm()) == DialogResult.OK) await Reload();
        }

        private async Task EditSelected()
        {
            if (_grid.CurrentRow?.Tag is not int id) { Ui.Error("Select a user first."); return; }
            await OpenUser(_users.FirstOrDefault(u => u.Id == id));
        }

        private async Task DeleteSelected()
        {
            var row = _grid.CurrentRow;
            if (row?.Tag is not int id) { Ui.Error("Select a user first."); return; }
            if (!Ui.Confirm($"Delete {row.Cells[0].Value}? You can restore it within 30 days from \"Recently deleted\".")) return;

            try
            {
                var error = await UsersService.DeleteAsync(id);
                if (error != null) Ui.Error(error);
                await Reload();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }
    }
}