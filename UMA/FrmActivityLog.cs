using Microsoft.EntityFrameworkCore;
using UMA.Core;

namespace UMA
{
    internal class FrmActivityLog : Form
    {
        public FrmActivityLog()
        {
            Text = "Activity log (latest 500)";
            Ui.StylePopup(this);
            ClientSize = new Size(960, 640);

            var grid = Ui.Grid("When", "Who", "What");
            Ui.StyleGrid(grid);
            grid.Columns[2].FillWeight = 200;

            var close = Ui.DialogButton("Close", false);
            close.DialogResult = DialogResult.Cancel;
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 77,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 14, 31, 0),
            };
            bar.Controls.Add(close);

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(31, 4, 31, 8) };
            body.Controls.Add(grid);

            Controls.Add(body);
            Controls.Add(bar);
            Controls.Add(Ui.TitlePanel("Activity log"));
            CancelButton = close;

            Load += async (_, _) =>
            {
                try
                {
                    using var db = Db.Open();
                    var rows = await db.Database.SqlQueryRaw<LogRow>(
                        "SELECT TOP 500 logged_at AS LoggedAt, user_name AS UserName, action AS Action FROM activity_log ORDER BY log_id DESC").ToListAsync();
                    foreach (var r in rows) grid.Rows.Add(r.LoggedAt.ToString("MMM d, yyyy h:mm tt"), r.UserName, r.Action);
                }
                catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
            };
        }
    }
}