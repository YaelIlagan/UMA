namespace UMA
{
    internal static class Ui
    {
        public static readonly Color Cream = Color.FromArgb(250, 247, 238);
        public static readonly Color Green = Color.FromArgb(22, 101, 52);
        public static readonly Color Red = Color.FromArgb(192, 0, 0);

        public static void Error(string message) =>
            MessageBox.Show(message, "UMA", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static bool Confirm(string message) =>
            MessageBox.Show(message, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        public static void Fill(ComboBox box, IEnumerable<Core.Option> items)
        {
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Items.Clear();
            foreach (var item in items) box.Items.Add(item);
        }

        public static int? SelectedId(ComboBox box) => (box.SelectedItem as Core.Option)?.Id;

        // Preselects the logged-in user. Staff cannot choose somebody else.
        public static void SelectCurrentUser(ComboBox box)
        {
            box.SelectedItem = box.Items.Cast<Core.Option>().FirstOrDefault(o => o.Id == Core.Session.User?.StaffId);
            box.Enabled = Core.Session.IsAdmin;
        }

        // ---------- Helpers for pages and dialogs that are built in code ----------

        public static Button Btn(string text, Color? color = null, int width = 140)
        {
            var button = new Button { Text = text, Size = new Size(width, 32), Margin = new Padding(0, 0, 8, 0) };
            if (color is { } c)
            {
                button.BackColor = c;
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
            }
            return button;
        }

        public static Label Title(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI Black", 20F, FontStyle.Bold),
            Margin = new Padding(0, 0, 24, 0),
        };

        // A read-only table with one column per header. Put the record's id in row.Tag.
        public static DataGridView Grid(params string[] headers)
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Cream,
            };
            foreach (var header in headers) grid.Columns.Add(header, header);
            return grid;
        }

        public static void RightAlign(DataGridView grid, params int[] columns)
        {
            foreach (var i in columns)
                grid.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        public static void AddRow(DataGridView grid, int id, params object[] cells) =>
            grid.Rows[grid.Rows.Add(cells)].Tag = id;

        // Turns a form into a small fixed dialog: one label + input per row, and a Save button. Returns the Save button.
        public static Button BuildForm(Form form, string title, params (string Label, Control Input)[] rows)
        {
            form.Text = title;
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;

            var table = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Padding = new Padding(12) };
            foreach (var (label, input) in rows)
            {
                input.Width = 260;
                table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left });
                table.Controls.Add(input);
            }

            var save = new Button { Text = "Save", AutoSize = true, Anchor = AnchorStyles.Right };
            table.Controls.Add(save, 1, rows.Length);
            form.Controls.Add(table);
            form.AcceptButton = save;
            return save;
        }
    }
}