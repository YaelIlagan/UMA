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

            button1.Click += LogOut;
            rbtnLogistics.CheckedChanged += (s, _) => { if (IsSelected(s)) ShowPage(pnlMain, new ucLogistics()); };
            rbtnCatalog.CheckedChanged += (s, _) => ShowPending(s, "Catalog");
            rbtnHistory.CheckedChanged += (s, _) => ShowPending(s, "History");
            rbtnUsers.CheckedChanged += (s, _) => ShowPending(s, "Users");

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

        private void ShowPending(object? sender, string name)
        {
            if (IsSelected(sender))
                ShowPage(pnlMain, new Label { Text = name + " is not converted yet.", TextAlign = ContentAlignment.MiddleCenter });
        }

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
