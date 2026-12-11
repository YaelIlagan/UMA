using Microsoft.EntityFrameworkCore;
using UMA.Core;

namespace UMA
{
    public partial class FrmLogIn : Form
    {
        public FrmLogIn()
        {
            InitializeComponent();

            txtPin.UseSystemPasswordChar = true;
            txtPin.MaxLength = 4;
            txtPin.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar);
            checkboxShowPassword.CheckedChanged += (_, _) => txtPin.UseSystemPasswordChar = !checkboxShowPassword.Checked;
            btnLogIn.Click += LogIn;
            AcceptButton = btnLogIn;
            Load += LoadUsers;

            // The X on the login form closes the program, so ask first
            FormClosing += (_, e) =>
            {
                if (e.CloseReason != CloseReason.UserClosing || DialogResult == DialogResult.OK) return;
                e.Cancel = !Ui.Confirm("Are you sure you want to exit UMA?");
            };
        }

        private async void LoadUsers(object? sender, EventArgs e)
        {
            try
            {
                using var db = Db.Open();
                var staff = await db.StaffMembers.AsNoTracking().Include(s => s.Account)
                    .Where(s => s.DeletedAt == null && s.Role.Trim().ToLower() != "driver")
                    .OrderBy(s => s.Name).ToListAsync();
                // Accounts with Admin access show "Admin"; everybody else shows their job title
                static string Title(Staff s) => s.Account?.Role == "Admin" ? "Admin" : s.Role;
                Ui.Fill(cbName, staff.Select(s => new Option(s.StaffId, $"{s.Name} - ({Title(s)})")));
                cbName.DropDownWidth = Math.Max(cbName.Width, 340);

                // The Admin is already selected, so they only need to type the PIN
                var admin = staff.FirstOrDefault(s => s.Account?.Role == "Admin");
                for (var i = 0; i < cbName.Items.Count; i++)
                    if (cbName.Items[i] is Option o && o.Id == admin?.StaffId) cbName.SelectedIndex = i;
                txtPin.Focus();
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private async void LogIn(object? sender, EventArgs e)
        {
            if (Ui.SelectedId(cbName) is not { } id)
            {
                Ui.Error("Choose your name and type your 4-digit PIN.");
                return;
            }

            btnLogIn.Enabled = false;
            try
            {
                var pin = txtPin.Text;
                var error = await AccountService.Login(id, pin);
                if (error != null)
                {
                    Ui.Error(error);
                    txtPin.Clear();
                    txtPin.Focus();
                    return;
                }
                if (Auth.WeakPin(pin)) Ui.Error("Your PIN is easy to guess. Please change it.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
            finally { btnLogIn.Enabled = true; }
        }
    }
}