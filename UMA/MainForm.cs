namespace UMA
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void ShowPage(Panel target, UserControl page)
        {
            while (target.Controls.Count > 0)
                target.Controls[0].Dispose();

            page.Dock = DockStyle.Fill;
            target.Controls.Add(page);

        }
        private void Form1_Load(object sender, EventArgs e)
        {

            ShowPage(pnlMain, new ucDashboard());
        }


        private void rbtnDashboard_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlMain, new ucDashboard());
        }

        private void rbtnAlerts_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlMain, new ucAlerts());
        }

        private void rbtnInventory_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlMain, new ucInventory());
        }

        private void rbtnFarmers_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlMain, new ucFarmers());
        }
    }
}
