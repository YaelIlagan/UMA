using UMA.Core;

namespace UMA
{
    // Add or edit a buyer (same rules as the website). Built in code, so it has no Designer file.
    internal sealed partial class FrmBuyer : Form
    {
        private readonly int? _id;
        private readonly TextBox _name = new() { MaxLength = 100 };
        private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox _contact = new() { MaxLength = 20 };

        public FrmBuyer(BuyerRow? row = null)
        {
            _id = row?.Id;
            var save = Ui.BuildForm(this, row == null ? "Add Buyer" : "Edit Buyer",
                ("Name", _name), ("Buyer type", _type), ("Contact number", _contact));

            _type.Items.AddRange(Logic.BuyerTypes.Cast<object>().ToArray());
            if (row != null)
            {
                _name.Text = row.Name;
                _type.SelectedItem = row.Type;
                _contact.Text = row.Contact;
            }
            save.Click += async (_, _) => await Save();
        }

        private async Task Save()
        {
            try
            {
                var error = await CatalogService.SaveBuyerAsync(_id, _name.Text, _type.SelectedItem as string, _contact.Text);
                if (error != null) Ui.Error(error);
                else DialogResult = DialogResult.OK;
            }
            catch (Exception) { Ui.Error("Could not save. Please check your input and try again."); }
        }
    }
}