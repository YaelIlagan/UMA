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

            // Menu text that fits the buttons (the earlier alignment fix)
            foreach (var menu in new[] { rbtnDashboard, rbtnAlerts, rbtnInventory, rbtnFarmers,
                                         rbtnLogistics, rbtnCatalog, rbtnUsers, rbtnHistory })
            {
                menu.Font = new Font("Segoe UI Black", 10.5F, FontStyle.Bold);
                menu.Padding = Padding.Empty;
                menu.TextAlign = ContentAlignment.MiddleCenter;
            }

            button1.Click += LogOut;

            // The X (and Alt+F4) logs out and goes back to the login form
            FormClosing += (_, e) => { if (e.CloseReason == CloseReason.UserClosing) LoggedOut = true; };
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
            AlignTables(page);
        }

        // Every table: text middle left; columns already set to the right (numbers) stay right
        private static void AlignTables(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is not DataGridView grid) { AlignTables(c); continue; }
                grid.RowsDefaultCellStyle.Alignment = grid.AlternatingRowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.NotSet;
                grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    var side = column.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight
                        ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
                    column.DefaultCellStyle.Alignment = column.HeaderCell.Style.Alignment = side;
                }
            }
        }

        // White profile card (picture, name, role) just above Log Out
        private void ShowUser()
        {
            var card = new Panel { BackColor = Color.FromArgb(38, 34, 32), Parent = button1.Parent };
            var nameFont = new Font("Segoe UI White", 10.5F, FontStyle.Bold);
            var roleFont = new Font("Segoe UI", 10F);
            card.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var back = new SolidBrush(Color.FromArgb(220, 235, 224));
                using var person = new SolidBrush(Color.FromArgb(120, 150, 130));
                g.FillRectangle(back, 8, 10, 50, 50);
                g.FillEllipse(person, 23, 18, 20, 20);
                g.FillPie(person, 16, 40, 34, 40, 180, 180);
                g.DrawLine(Pens.White, 68, 10, 68, 60);

                const TextFormatFlags flags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                var width = card.Width - 82;
                TextRenderer.DrawText(g, Session.User?.Name, nameFont, new Rectangle(76, 10, width, 26), Color.White, flags);
                TextRenderer.DrawText(g, Session.IsAdmin ? "Admin" : "Staff", roleFont, new Rectangle(76, 38, width, 24), Color.White, flags);
            };
            void Place() => card.SetBounds(button1.Left, button1.Top - 78, button1.Width, 70);
            button1.LocationChanged += (_, _) => Place();
            button1.SizeChanged += (_, _) => Place();
            Place();
            card.BringToFront();
        }

        private static bool IsSelected(object? sender) => sender is RadioButton { Checked: true };


        private void Form1_Load(object sender, EventArgs e)
        {
            Text = $"UMA - {Session.User?.Name}";
            ShowUser();

            if (Session.IsAdmin)
            {
                ShowPage(pnlMain, new ucDashboard());
                return;
            }

            // Staff may only open Inventory and Logistics
            foreach (var hidden in new Control[] { rbtnDashboard, rbtnAlerts, rbtnFarmers, rbtnCatalog, rbtnHistory, rbtnUsers, label2, label3, label4, label7, label8, label9 })
                hidden.Visible = false;

            // Close the empty space left by the Admin menu
            var shift = label5.Top - label2.Top;
            foreach (var kept in new Control[] { label5, label6, rbtnInventory }) kept.Top -= shift;
            rbtnLogistics.Top = rbtnInventory.Bottom + 3;
            label1.Top = rbtnLogistics.Bottom + 8;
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