namespace UMA
{
    internal static class Ui
    {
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
    }
}
