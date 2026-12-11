using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using UMA.Core;

namespace UMA
{
    public partial class FrmNewPickup : Form
    {
        // True while the form fills a box by itself, so the change events do not run twice
        private bool _busy;

        // Set when an existing pick-up is being edited
        private readonly int? _editId;

        public FrmNewPickup()
        {
            InitializeComponent();

            Text = "New Pickup";
            label2.Text = "New Pickup";

            // Filled in by the program
            txtPickupLocation.ReadOnly = true;
            txtPickupLocation.TabStop = false;
            txtExpectedTravel.ReadOnly = true;
            txtExpectedTravel.TabStop = false;

            // Road distance: numbers and one dot only
            txtRoadDistance.MaxLength = 7;
            txtRoadDistance.KeyPress += (_, e) =>
                e.Handled = !char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar) && e.KeyChar != '.';

            // Date: from 6 days ago to 89 days ahead (the rule is 7 days back and 90 days ahead, including the time)
            var now = Logic.Now();
            dateTimePickerDatePickup.MinDate = now.Date.AddDays(-6);
            dateTimePickerDatePickup.MaxDate = now.Date.AddDays(89);
            dateTimePickerDatePickup.Value = now.Date;
            dateTimePickerTimePickup.Format = DateTimePickerFormat.Custom;
            dateTimePickerTimePickup.CustomFormat = "hh:mm tt";
            dateTimePickerTimePickup.ShowUpDown = true;
            dateTimePickerTimePickup.Value = now;

            cbFarmerSupplier.SelectedIndexChanged += (_, _) => FarmerOrDestinationChanged(fillLocation: true);
            cbDeliveryDestination.SelectedIndexChanged += (_, _) => FarmerOrDestinationChanged(fillLocation: false);
            cbVehicle.SelectedIndexChanged += (_, _) => UpdateEstimate();
            txtRoadDistance.TextChanged += (_, _) => UpdateEstimate();

            btnLogIn.Click += Save;                                      // the Save button
            button1.Click += (_, _) => DialogResult = DialogResult.Cancel;
            Load += LoadLists;
        }

        // Opens the form to edit an existing pick-up
        public FrmNewPickup(int editId) : this()
        {
            _editId = editId;
            Text = "Edit Pickup";
            label2.Text = "Edit Pickup";
        }

        private async void LoadLists(object? sender, EventArgs e)
        {
            btnLogIn.Enabled = false;
            try
            {
                var lists = await LogisticsService.Lists();
                Ui.Fill(cbFarmerSupplier, lists.Farmers);
                Ui.Fill(cbVegetablePickup, lists.Vegetables);
                Ui.Fill(cbAssignedDriver, lists.Drivers);
                FillText(cbVehicle, lists.Vehicles);
                FillText(cbDeliveryDestination, lists.Destinations);
                UpdateEstimate();

                if (_editId is int id)
                {
                    var pickup = await LogisticsService.GetPickupAsync(id);
                    var problem = pickup == null ? "That pick-up no longer exists."
                        : pickup.Actual != null ? "This pick-up is already completed, so it can't be edited."
                        : null;
                    if (problem != null)
                    {
                        Ui.Error(problem);
                        DialogResult = DialogResult.Cancel;
                        return;
                    }
                    FillForEdit(pickup!);
                }
                btnLogIn.Enabled = true;

                if (lists.Drivers.Count == 0)
                    Ui.Error("There is no driver yet. Add a user whose job title is \"Driver\" first.");
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }

        // Puts the saved values into the boxes. The saved distance is kept (it is not estimated again).
        private void FillForEdit(PickupEdit pickup)
        {
            _busy = true;
            try
            {
                SelectById(cbFarmerSupplier, pickup.FarmerId);
                SelectById(cbVegetablePickup, pickup.VegetableId);
                SelectById(cbAssignedDriver, pickup.DriverId);
                cbVehicle.SelectedItem = pickup.Vehicle;
                cbDeliveryDestination.SelectedItem = pickup.Destination;
                txtPickupLocation.Text = (cbFarmerSupplier.SelectedItem as FarmerOption)?.Location ?? "";
                txtRoadDistance.Text = pickup.Km?.ToString("0.0#", CultureInfo.InvariantCulture) ?? "";
                label14.Text = "This is the saved distance.\nYou can change the number.";

                // An old pick-up may be outside the usual date range. Show its real date so nothing is changed by surprise.
                var picker = dateTimePickerDatePickup;
                if (pickup.Scheduled.Date < picker.MinDate) picker.MinDate = pickup.Scheduled.Date;
                if (pickup.Scheduled.Date > picker.MaxDate) picker.MaxDate = pickup.Scheduled.Date;
                picker.Value = pickup.Scheduled.Date;
                dateTimePickerTimePickup.Value = pickup.Scheduled;
            }
            finally { _busy = false; }
            UpdateEstimate();
        }

        private static void SelectById(ComboBox box, int? id) =>
            box.SelectedItem = box.Items.Cast<Option>().FirstOrDefault(o => o.Id == id);

        private static void FillText(ComboBox box, IEnumerable<string> items)
        {
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Items.Clear();
            foreach (var item in items) box.Items.Add(item);
        }

        // Pickup location follows the farmer. The distance is estimated again when the farmer or the destination changes.
        private void FarmerOrDestinationChanged(bool fillLocation)
        {
            if (_busy) return;
            var farmer = cbFarmerSupplier.SelectedItem as FarmerOption;
            if (fillLocation) txtPickupLocation.Text = farmer?.Location ?? "";

            var destination = cbDeliveryDestination.SelectedItem as string;
            if (farmer != null && destination != null)
            {
                _busy = true;
                try
                {
                    var km = LogisticsService.EstimateKm(farmer.Location, destination);
                    txtRoadDistance.Text = km?.ToString("0.0", CultureInfo.InvariantCulture) ?? "";
                    label14.Text = km != null
                        ? "Estimated automatically from the farm's\nprovince. You can change the number."
                        : "This place is not in the distance table.\nPlease type the road distance.";
                }
                finally { _busy = false; }
            }
            UpdateEstimate();
        }

        // Estimated duration and expected travel days
        private void UpdateEstimate()
        {
            if (_busy) return;

            var farmer = cbFarmerSupplier.SelectedItem as FarmerOption;
            var destination = cbDeliveryDestination.SelectedItem as string;
            var vehicle = cbVehicle.SelectedItem as string;

            var warning = vehicle == "Tricycle Sidecar" && farmer != null && destination != null
                          && !Logic.SameProvince(farmer.Location, destination)
                ? "The Tricycle Sidecar can only be used inside the farm's province."
                : "";

            string message;
            txtExpectedTravel.Text = "";
            if (!double.TryParse(txtRoadDistance.Text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var km) || km <= 0)
            {
                message = farmer == null || destination == null
                    ? "Choose the farmer and the destination to see\nthe estimate."
                    : "Type the road distance to see\nthe estimate.";
            }
            else if (vehicle == null)
            {
                message = "Choose a vehicle to see\nthe estimate.";
            }
            else
            {
                var trip = LogisticsService.Estimate(km, vehicle);
                message = LogisticsService.DurationText(trip.Minutes);
                txtExpectedTravel.Text = trip.TravelDays.ToString(CultureInfo.InvariantCulture);
            }

            label16.Text = warning.Length > 0 ? message + "\n" + warning : message;
            label16.ForeColor = warning.Length > 0 ? Color.Firebrick : Color.Black;
        }

        private async void Save(object? sender, EventArgs e)
        {
            if (!Ui.Confirm("Is everything correct? This will be saved.")) return;

            btnLogIn.Enabled = false;
            try
            {
                var date = dateTimePickerDatePickup.Value;
                var time = dateTimePickerTimePickup.Value;
                var when = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);

                var error = await LogisticsService.SchedulePickupAsync(
                    Ui.SelectedId(cbFarmerSupplier), Ui.SelectedId(cbVegetablePickup), Ui.SelectedId(cbAssignedDriver),
                    cbVehicle.SelectedItem as string, cbDeliveryDestination.SelectedItem as string,
                    txtRoadDistance.Text, when, _editId);
                if (error != null) Ui.Error(error);
                else DialogResult = DialogResult.OK;
            }
            catch (Exception) { Ui.Error("Could not save. Please check your input and try again."); }
            finally { btnLogIn.Enabled = true; }
        }
    }
}
