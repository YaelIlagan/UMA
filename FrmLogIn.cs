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
        }

        private async void LoadUsers(object? sender, EventArgs e)
        {
            try { Ui.Fill(cbName, await AccountService.Users()); }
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
