using UMA.Core;

namespace UMA
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                var notes = Db.Initialize();
                if (notes.Count > 0) MessageBox.Show(string.Join(Environment.NewLine, notes), "UMA");
                Task.Run(Db.Purge).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Ui.Error("Cannot open the database. Check appsettings.json.\n\n" + ex.GetBaseException().Message);
                return;
            }

            // Log in, use the app, and come back here after Log Out
            while (true)
            {
                using (var login = new FrmLogIn())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                using var main = new MainForm();
                Application.Run(main);
                if (!main.LoggedOut) return;
                Session.User = null;
            }
        }
    }
}
