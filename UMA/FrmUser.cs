using UMA.Core;

namespace UMA
{
    // Add or edit a user (same rules as the website). Built in code, so it has no Designer file.
    internal sealed partial class FrmUser : Form
    {
        private readonly int? _id;
        private readonly TextBox _name = new() { MaxLength = 100 };
        private readonly ComboBox _role = new() { DropDownStyle = ComboBoxStyle.DropDown, MaxLength = 100 };
        private readonly TextBox _contact = new() { MaxLength = 20 };
        private readonly TextBox _pin = new() { MaxLength = 4, UseSystemPasswordChar = true };

        public FrmUser(UserRow? row = null)
        {
            _id = row?.Id;
            var save = Ui.BuildForm(this, row == null ? "Add User" : "Edit User",
                ("Name", _name),
                ("Role (job title)", _role),
                ("Contact number", _contact),
                (row == null ? "PIN (4 digits)" : "New PIN (empty = keep)", _pin));

            // Owner / Manager / Admin get full access. Every other role is Staff. "Driver" can be assigned to pick-ups.
            _role.Items.AddRange(new object[] { "Owner / Admin", "Manager", "Cashier", "Driver", "Warehouse Staff" });
            _pin.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar);

            // No PIN needed for a driver
            _role.TextChanged += (_, _) =>
            {
                _pin.Enabled = !_role.Text.Trim().Equals("driver", StringComparison.OrdinalIgnoreCase);
                if (!_pin.Enabled) _pin.Clear();
            };

            if (row != null)
            {
                _name.Text = row.Name;
                _role.Text = row.Job;
                _contact.Text = row.Contact;
            }
            save.Click += async (_, _) => await Save();
        }

        private async Task Save()
        {
            try
            {
                var error = await UsersService.SaveAsync(_id, _name.Text, _role.Text, _contact.Text, _pin.Text);
                if (error != null) Ui.Error(error);
                else DialogResult = DialogResult.OK;
            }
            catch (Exception) { Ui.Error("Could not save. Please check your input and try again."); }
        }
    }
}