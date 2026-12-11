using UMA.Core;

namespace UMA
{
    public partial class FrmStockIn : Form
    {
        public FrmStockIn()
        {
            InitializeComponent();
            Text = "Stock In";

            var today = Logic.Today().ToDateTime(TimeOnly.MinValue);
            dateTimePickerDateReceived.MinDate = today.AddDays(-30);
            dateTimePickerDateReceived.MaxDate = today.AddDays(1).AddSeconds(-1);
            dateTimePickerDateReceived.Value = today;

            cbQualityGrade.DropDownStyle = ComboBoxStyle.DropDownList;
            cbQualityGrade.Items.Clear();
            cbQualityGrade.Items.AddRange(new object[] { "A", "B", "C" });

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
                Ui.Fill(cbFarmer, lists.Farmers);
                Ui.Fill(cbVegetable, lists.Vegetables);
                Ui.Fill(cbReceivedBy, lists.Staff);
                Ui.SelectCurrentUser(cbReceivedBy);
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
                var error = await InventoryService.StockInAsync(
                    Ui.SelectedId(cbFarmer), Ui.SelectedId(cbVegetable), Ui.SelectedId(cbReceivedBy),
                    DateOnly.FromDateTime(dateTimePickerDateReceived.Value),
                    txtQuantity.Text, cbQualityGrade.SelectedItem as string, txtPricePerKg.Text);
                if (error != null) Ui.Error(error);
                else DialogResult = DialogResult.OK;
            }
            catch (Exception) { Ui.Error("Could not save. Please check your input and try again."); }
            finally { btnLogIn.Enabled = true; }
        }
    }
}