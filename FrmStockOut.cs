using UMA.Core;

namespace UMA
{
    public partial class FrmStockOut : Form
    {
        public FrmStockOut()
        {
            InitializeComponent();

            var today = Logic.Today().ToDateTime(TimeOnly.MinValue);
            dateTimePickerDateSold.MinDate = today.AddDays(-30);
            dateTimePickerDateSold.MaxDate = today.AddDays(1).AddSeconds(-1);
            dateTimePickerDateSold.Value = today;

            btnLogIn.Click += Save;                                      // the Save button
            button1.Click += (_, _) => DialogResult = DialogResult.Cancel;
            Load += LoadLists;
        }

        private async void LoadLists(object? sender, EventArgs e)
        {
            btnLogIn.Enabled = false;
            try
            {
                var lists = await InventoryService.Lists();
                Ui.Fill(cbVegetable, lists.Vegetables);
                Ui.Fill(cbBuyer, lists.Buyers);
                Ui.Fill(cbHandledBy, lists.Staff);
                Ui.SelectCurrentUser(cbHandledBy);
                btnLogIn.Enabled = true;
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        private async void Save(object? sender, EventArgs e)
        {
            if (!Ui.Confirm("Is everything correct? This will be saved.")) return;

            btnLogIn.Enabled = false;
            try
            {
                var error = await InventoryService.StockOutAsync(
                    Ui.SelectedId(cbVegetable), Ui.SelectedId(cbBuyer), Ui.SelectedId(cbHandledBy),
                    DateOnly.FromDateTime(dateTimePickerDateSold.Value),
                    txtQuantity.Text, txtPricePerKg.Text);
                if (error != null) Ui.Error(error);
                else DialogResult = DialogResult.OK;
            }
            catch (Exception) { Ui.Error("Could not save. Please check your input and try again."); }
            finally { btnLogIn.Enabled = true; }
        }
    }
}
