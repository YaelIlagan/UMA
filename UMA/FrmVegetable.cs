using UMA.Core;

namespace UMA
{
    // Add or edit a vegetable (same rules as the website). Built in code, so it has no Designer file.
    internal sealed partial class FrmVegetable : Form
    {
        private readonly int? _id;
        private readonly ComboBox _name = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown _shelf = new() { Minimum = 1, Maximum = 90, Value = 7 };
        private readonly Label _hint = new() { AutoSize = true, ForeColor = Color.DimGray, MaximumSize = new Size(260, 0) };

        public FrmVegetable(VegetableRow? row = null)
        {
            _id = row?.Id;
            var save = Ui.BuildForm(this, row == null ? "Add Vegetable" : "Edit Vegetable",
                ("Vegetable", _name), ("Shelf life (days)", _shelf), ("Category", _hint));

            _name.Items.AddRange(Logic.KnownVegetables.Select(v => v.Name).OrderBy(n => n).Cast<object>().ToArray());
            _name.SelectedIndexChanged += (_, _) => ShowCategory(true);

            if (row != null)
            {
                _name.SelectedItem = row.Name;
                _shelf.Value = Math.Clamp(row.ShelfLifeDays, (int)_shelf.Minimum, (int)_shelf.Maximum);
                ShowCategory(false);
            }
            save.Click += async (_, _) => await Save();
        }

        // Shows the category and its allowed range. A newly chosen vegetable also gets its usual shelf life.
        private void ShowCategory(bool useUsualDays)
        {
            var known = Logic.KnownVegetables.FirstOrDefault(v => v.Name == (_name.SelectedItem as string));
            if (known.Name == null) { _hint.Text = ""; return; }

            var cat = Logic.VegetableCategories.FirstOrDefault(c => c.Name == known.Category);
            _hint.Text = $"{known.Category} (keeps {cat.Min} to {cat.Max} days)";
            if (useUsualDays) _shelf.Value = Math.Clamp(known.Days, (int)_shelf.Minimum, (int)_shelf.Maximum);
        }

        private async Task Save()
        {
            try
            {
                var error = await CatalogService.SaveVegetableAsync(_id, _name.SelectedItem as string, (int)_shelf.Value);
                if (error != null) Ui.Error(error);
                else DialogResult = DialogResult.OK;
            }
            catch (Exception) { Ui.Error("Could not save. Please check your input and try again."); }
        }
    }
}