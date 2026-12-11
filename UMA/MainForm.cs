using UMA.Core;

namespace UMA
{
    public partial class MainForm : Form
    {
        private readonly System.Windows.Forms.Timer _purgeTimer = new() { Interval = 6 * 60 * 60 * 1000 };

        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            foreach (var menu in new[] { rbtnDashboard, rbtnAlerts, rbtnInventory, rbtnFarmers,
                             rbtnLogistics, rbtnCatalog, rbtnUsers, rbtnHistory })
            {
                menu.Font = new Font("Segoe UI Black", 10.5F, FontStyle.Bold);
                menu.Padding = Padding.Empty;
                menu.TextAlign = ContentAlignment.MiddleCenter;
            }
            button1.Click += LogOut;
            rbtnLogistics.CheckedChanged += (s, _) => { if (IsSelected(s)) ShowPage(pnlMain, new ucLogistics()); };
            rbtnCatalog.CheckedChanged += (s, _) => { if (IsSelected(s)) ShowPage(pnlMain, new ucCatalog()); };
            rbtnHistory.CheckedChanged += (s, _) => { if (IsSelected(s)) ShowPage(pnlMain, new ucHistory()); };
            rbtnUsers.CheckedChanged += (s, _) => { if (IsSelected(s)) ShowPage(pnlMain, new ucUsers()); };

            _purgeTimer.Tick += async (_, _) => await Db.Purge();
            _purgeTimer.Start();
            FormClosed += (_, _) => _purgeTimer.Dispose();
        }

        private void ShowPage(Panel target, Control page)
        {
            while (target.Controls.Count > 0)
                target.Controls[0].Dispose();

            page.Dock = DockStyle.Fill;
            target.Controls.Add(page);
        }

        private static bool IsSelected(object? sender) => sender is RadioButton { Checked: true };


        private void Form1_Load(object sender, EventArgs e)
        {
            Text = $"UMA - {Session.User?.Name}";

            if (Session.IsAdmin)
            {
                ShowPage(pnlMain, new ucDashboard());
                return;
            }

            // Staff may only open Inventory and Logistics
            foreach (var hidden in new Control[] { rbtnDashboard, rbtnAlerts, rbtnFarmers, rbtnCatalog, rbtnHistory, rbtnUsers, label2, label8 })
                hidden.Visible = false;
            rbtnInventory.Checked = true;
        }

        private void LogOut(object? sender, EventArgs e)
        {
            if (!Ui.Confirm("Log out?")) return;
            LoggedOut = true;
            Close();
        }

        private void rbtnDashboard_CheckedChanged(object sender, EventArgs e)
        {
            if (IsSelected(sender) && Session.IsAdmin) ShowPage(pnlMain, new ucDashboard());
        }

        private void rbtnAlerts_CheckedChanged(object sender, EventArgs e)
        {
            if (IsSelected(sender)) ShowPage(pnlMain, new ucAlerts());
        }

        private void rbtnInventory_CheckedChanged(object sender, EventArgs e)
        {
            if (IsSelected(sender)) ShowPage(pnlMain, new ucInventory());
        }

        private void rbtnFarmers_CheckedChanged(object sender, EventArgs e)
        {
            if (IsSelected(sender)) ShowPage(pnlMain, new ucFarmers());
        }
    }
}
