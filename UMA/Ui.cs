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

        // One look for the page: clear buttons, readable text, green table headers
        public static void Polish(Control parent)
        {
            var green = Color.FromArgb(22, 101, 52);
            foreach (Control c in parent.Controls)
            {
                if (c is Button button)
                {
                    var color = button.Text.StartsWith("Delete") ? Color.Firebrick
                        : button.Text is "Edit" or "Stock Out" ? Color.RoyalBlue
                        : button.Text.StartsWith("Add") || button.Text == "Stock In" ? green
                        : Color.FromArgb(75, 85, 99);
                    button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    button.AutoSize = false;
                    button.Size = new Size(TextRenderer.MeasureText(button.Text, button.Font).Width + 40, 42);
                    button.FlatStyle = FlatStyle.Flat;
                    button.ForeColor = Color.White;
                    button.Cursor = Cursors.Hand;
                    void Paint() => button.BackColor = button.Enabled ? color : Color.Gainsboro;
                    button.EnabledChanged += (_, _) => Paint();
                    Paint();
                }
                else if (c is DataGridView grid)
                {
                    grid.EnableHeadersVisualStyles = false;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = green;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                    grid.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
                    grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 247, 242);
                    grid.RowTemplate.Height = 34;
                }
                else if (c is Label label && label.Font.SizeInPoints < 16)
                {
                    label.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    label.ForeColor = green;
                }
                else if (c is TabControl tabs)
                {
                    // Big tabs; the selected one is solid green
                    tabs.Font = new Font("Segoe UI", 11F);
                    tabs.SizeMode = TabSizeMode.Fixed;
                    tabs.ItemSize = new Size(170, 44);
                    tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
                    tabs.Cursor = Cursors.Hand;
                    foreach (TabPage page in tabs.TabPages) page.Cursor = Cursors.Default;
                    tabs.DrawItem += (_, e) =>
                    {
                        var selected = e.Index == tabs.SelectedIndex;
                        using var back = new SolidBrush(selected ? green : Color.Gainsboro);
                        using var font = new Font("Segoe UI", 12F, FontStyle.Bold);
                        e.Graphics.FillRectangle(back, e.Bounds);
                        TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, font, e.Bounds,
                            selected ? Color.White : Color.Black,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    };
                }
                else if (c is ComboBox or TextBox) c.Font = new Font("Segoe UI", 11F);

                if (c is FlowLayoutPanel { Dock: DockStyle.Bottom }) c.Height = 64;
                if (c is not DataGridView) Polish(c);
            }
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

        // ---------- Pop-up look (same as the Stock In form) ----------

        // Green of the Save buttons
        public static readonly Color Brand = Color.FromArgb(27, 122, 68);
        static Icon? _appIcon;

        // The UMA icon of the main window, so every pop-up has the same icon in its title bar
        public static Icon? AppIcon => _appIcon ??=
            (Icon?)new System.ComponentModel.ComponentResourceManager(typeof(MainForm)).GetObject("$this.Icon");

        // White, fixed-size pop-up (no maximize / minimize) with the UMA icon
        public static void StylePopup(Form form)
        {
            form.BackColor = Color.White;
            form.Font = new Font("Segoe UI", 9.75F);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.StartPosition = FormStartPosition.CenterParent;
            if (AppIcon is { } icon) form.Icon = icon;
        }

        // Big black title at the top of a pop-up
        public static Label PopupTitle(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI Black", 15F, FontStyle.Bold),
            ForeColor = Color.Black,
            BackColor = Color.Transparent,
        };

        // A title strip to dock at the top of list pop-ups
        public static Panel TitlePanel(string text)
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Color.White };
            var title = PopupTitle(text);
            title.Location = new Point(25, 16);
            panel.Controls.Add(title);
            return panel;
        }

        // Green (primary) or outlined (Cancel / Close) button, like Save and Cancel on Stock In
        public static Button DialogButton(string text, bool primary, int width = 114)
        {
            var font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            var button = new Button
            {
                Text = text,
                Size = new Size(Math.Max(width, TextRenderer.MeasureText(text, font).Width + 36), 47),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Font = font,
            };
            button.FlatAppearance.BorderColor = Brand;
            if (primary)
            {
                button.BackColor = Brand;
                button.ForeColor = Color.White;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 101, 52);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 79, 41);
            }
            else
            {
                button.BackColor = Color.WhiteSmoke;
                button.ForeColor = Color.Black;
                button.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
                button.FlatAppearance.MouseDownBackColor = Color.Silver;
            }
            return button;
        }

        // Red button for things that can't be undone
        public static Button DangerButton(string text, int width = 114)
        {
            var button = DialogButton(text, true, width);
            button.BackColor = Red;
            button.FlatAppearance.BorderColor = Red;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 0, 0);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(128, 0, 0);
            return button;
        }

        // Clean table for list pop-ups: green header, thin lines, soft green selection
        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.Gainsboro;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Brand;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Brand;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(198, 228, 207);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 247, 242);
            grid.RowTemplate.Height = 32;
        }

        // Shared look of the small pop-up forms (same as Stock In): white page, big black title,
        // bold labels above the boxes, Cancel and a green Save. Returns the Save button.
        public static Button BuildForm(Form form, string title, params (string Label, Control Input)[] rows)
        {
            StylePopup(form);
            form.Text = title;
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            var page = new TableLayoutPanel { ColumnCount = 1, AutoSize = true, BackColor = Color.White };

            var heading = PopupTitle(title);
            heading.Margin = new Padding(25, 16, 0, 0);
            page.Controls.Add(heading);

            var first = true;
            foreach (var (label, input) in rows)
            {
                page.Controls.Add(new Label
                {
                    Text = label,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
                    ForeColor = Color.Black,
                    BackColor = Color.Transparent,
                    Margin = new Padding(31, first ? 22 : 14, 31, 4),
                });
                first = false;

                input.Font = input is Label ? new Font("Segoe UI", 9.75F) : new Font("Segoe UI", 11.25F);
                input.Width = 377;
                input.Margin = new Padding(31, 0, 31, 0);
                page.Controls.Add(input);
            }

            var save = DialogButton("Save", true);
            var cancel = DialogButton("Cancel", false);
            cancel.DialogResult = DialogResult.Cancel;
            save.Margin = Padding.Empty;
            cancel.Margin = new Padding(0, 0, 7, 0);

            var buttons = new FlowLayoutPanel
            {
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0, 26, 31, 20),
                BackColor = Color.White,
            };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(save);
            page.Controls.Add(buttons);

            form.Controls.Add(page);
            form.AcceptButton = save;
            form.CancelButton = cancel;
            return save;
        }
    }
}