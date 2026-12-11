namespace UMA
{
    partial class FrmNewPickup
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmNewPickup));
            button1 = new Button();
            txtRoadDistance = new TextBox();
            label6 = new Label();
            label7 = new Label();
            cbVehicle = new ComboBox();
            label8 = new Label();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            cbVegetablePickup = new ComboBox();
            label2 = new Label();
            btnLogIn = new Button();
            label1 = new Label();
            cbFarmerSupplier = new ComboBox();
            txtPickupLocation = new TextBox();
            cbDeliveryDestination = new ComboBox();
            cbAssignedDriver = new ComboBox();
            dateTimePickerDatePickup = new DateTimePicker();
            txtSchedulePickupDate = new Label();
            txtExpectedTravel = new TextBox();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            dateTimePickerTimePickup = new DateTimePicker();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.WhiteSmoke;
            button1.FlatAppearance.BorderColor = Color.FromArgb(27, 122, 68);
            button1.FlatAppearance.MouseDownBackColor = Color.Silver;
            button1.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(511, 538);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(114, 47);
            button1.TabIndex = 49;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = false;
            // 
            // txtRoadDistance
            // 
            txtRoadDistance.BackColor = Color.White;
            txtRoadDistance.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRoadDistance.Location = new Point(408, 133);
            txtRoadDistance.Margin = new Padding(3, 4, 3, 4);
            txtRoadDistance.Name = "txtRoadDistance";
            txtRoadDistance.Size = new Size(338, 32);
            txtRoadDistance.TabIndex = 47;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(408, 105);
            label6.Name = "label6";
            label6.Size = new Size(167, 23);
            label6.TabIndex = 46;
            label6.Text = "Road Distance (km)";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(26, 504);
            label7.Name = "label7";
            label7.Size = new Size(66, 23);
            label7.TabIndex = 45;
            label7.Text = "Vehicle";
            // 
            // cbVehicle
            // 
            cbVehicle.BackColor = Color.White;
            cbVehicle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbVehicle.FormattingEnabled = true;
            cbVehicle.Location = new Point(26, 531);
            cbVehicle.Margin = new Padding(3, 4, 3, 4);
            cbVehicle.Name = "cbVehicle";
            cbVehicle.Size = new Size(338, 33);
            cbVehicle.TabIndex = 44;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(26, 429);
            label8.Name = "label8";
            label8.Size = new Size(137, 23);
            label8.TabIndex = 43;
            label8.Text = "Assigned Driver";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(26, 325);
            label4.Name = "label4";
            label4.Size = new Size(172, 23);
            label4.TabIndex = 42;
            label4.Text = "Delivery destination";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(26, 252);
            label5.Name = "label5";
            label5.Size = new Size(133, 23);
            label5.TabIndex = 41;
            label5.Text = "Pickup location";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(26, 179);
            label3.Name = "label3";
            label3.Size = new Size(226, 23);
            label3.TabIndex = 39;
            label3.Text = "Vegetable being picked up";
            // 
            // cbVegetablePickup
            // 
            cbVegetablePickup.BackColor = Color.White;
            cbVegetablePickup.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbVegetablePickup.FormattingEnabled = true;
            cbVegetablePickup.Location = new Point(26, 205);
            cbVegetablePickup.Margin = new Padding(3, 4, 3, 4);
            cbVegetablePickup.Name = "cbVegetablePickup";
            cbVegetablePickup.Size = new Size(338, 33);
            cbVegetablePickup.TabIndex = 38;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 16);
            label2.Name = "label2";
            label2.Size = new Size(160, 35);
            label2.TabIndex = 37;
            label2.Text = "New Pickup";
            // 
            // btnLogIn
            // 
            btnLogIn.BackColor = Color.FromArgb(27, 122, 68);
            btnLogIn.FlatAppearance.BorderColor = Color.FromArgb(27, 122, 68);
            btnLogIn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 79, 41);
            btnLogIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 101, 52);
            btnLogIn.FlatStyle = FlatStyle.Flat;
            btnLogIn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogIn.ForeColor = Color.White;
            btnLogIn.Location = new Point(632, 538);
            btnLogIn.Margin = new Padding(3, 4, 3, 4);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(114, 47);
            btnLogIn.TabIndex = 36;
            btnLogIn.Text = "Save";
            btnLogIn.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 105);
            label1.Name = "label1";
            label1.Size = new Size(152, 23);
            label1.TabIndex = 35;
            label1.Text = "Farmer / Supplier";
            // 
            // cbFarmerSupplier
            // 
            cbFarmerSupplier.BackColor = Color.White;
            cbFarmerSupplier.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbFarmerSupplier.FormattingEnabled = true;
            cbFarmerSupplier.Location = new Point(26, 132);
            cbFarmerSupplier.Margin = new Padding(3, 4, 3, 4);
            cbFarmerSupplier.Name = "cbFarmerSupplier";
            cbFarmerSupplier.Size = new Size(338, 33);
            cbFarmerSupplier.TabIndex = 33;
            // 
            // txtPickupLocation
            // 
            txtPickupLocation.BackColor = Color.White;
            txtPickupLocation.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPickupLocation.Location = new Point(26, 279);
            txtPickupLocation.Margin = new Padding(3, 4, 3, 4);
            txtPickupLocation.Name = "txtPickupLocation";
            txtPickupLocation.Size = new Size(338, 32);
            txtPickupLocation.TabIndex = 50;
            // 
            // cbDeliveryDestination
            // 
            cbDeliveryDestination.BackColor = Color.White;
            cbDeliveryDestination.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbDeliveryDestination.FormattingEnabled = true;
            cbDeliveryDestination.Location = new Point(26, 352);
            cbDeliveryDestination.Margin = new Padding(3, 4, 3, 4);
            cbDeliveryDestination.Name = "cbDeliveryDestination";
            cbDeliveryDestination.Size = new Size(338, 33);
            cbDeliveryDestination.TabIndex = 51;
            // 
            // cbAssignedDriver
            // 
            cbAssignedDriver.BackColor = Color.White;
            cbAssignedDriver.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbAssignedDriver.FormattingEnabled = true;
            cbAssignedDriver.Location = new Point(26, 457);
            cbAssignedDriver.Margin = new Padding(3, 4, 3, 4);
            cbAssignedDriver.Name = "cbAssignedDriver";
            cbAssignedDriver.Size = new Size(338, 33);
            cbAssignedDriver.TabIndex = 52;
            // 
            // dateTimePickerDatePickup
            // 
            dateTimePickerDatePickup.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDatePickup.Format = DateTimePickerFormat.Short;
            dateTimePickerDatePickup.Location = new Point(408, 476);
            dateTimePickerDatePickup.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerDatePickup.Name = "dateTimePickerDatePickup";
            dateTimePickerDatePickup.Size = new Size(181, 32);
            dateTimePickerDatePickup.TabIndex = 54;
            // 
            // txtSchedulePickupDate
            // 
            txtSchedulePickupDate.AutoSize = true;
            txtSchedulePickupDate.BackColor = Color.Transparent;
            txtSchedulePickupDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSchedulePickupDate.Location = new Point(408, 448);
            txtSchedulePickupDate.Name = "txtSchedulePickupDate";
            txtSchedulePickupDate.Size = new Size(271, 23);
            txtSchedulePickupDate.TabIndex = 53;
            txtSchedulePickupDate.Text = "Scheduled pickup date and time";
            // 
            // txtExpectedTravel
            // 
            txtExpectedTravel.BackColor = Color.White;
            txtExpectedTravel.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtExpectedTravel.Location = new Point(408, 370);
            txtExpectedTravel.Margin = new Padding(3, 4, 3, 4);
            txtExpectedTravel.Name = "txtExpectedTravel";
            txtExpectedTravel.Size = new Size(338, 32);
            txtExpectedTravel.TabIndex = 56;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(408, 342);
            label10.Name = "label10";
            label10.Size = new Size(187, 23);
            label10.TabIndex = 55;
            label10.Text = "Expected travel (days)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Green;
            label11.Location = new Point(26, 73);
            label11.Name = "label11";
            label11.Size = new Size(198, 25);
            label11.TabIndex = 57;
            label11.Text = "Delivery Information";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label12.ForeColor = Color.Green;
            label12.Location = new Point(25, 401);
            label12.Name = "label12";
            label12.Size = new Size(259, 25);
            label12.TabIndex = 58;
            label12.Text = "Transportation Information";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.Transparent;
            label13.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label13.Location = new Point(407, 420);
            label13.Name = "label13";
            label13.Size = new Size(205, 25);
            label13.TabIndex = 59;
            label13.Text = "Schedule Information";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(408, 173);
            label14.Name = "label14";
            label14.Size = new Size(370, 46);
            label14.TabIndex = 60;
            label14.Text = "Calculated automatically when you choose the \r\nfarmer and the destination.";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.Transparent;
            label15.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label15.ForeColor = Color.Green;
            label15.Location = new Point(408, 233);
            label15.Name = "label15";
            label15.Size = new Size(257, 25);
            label15.TabIndex = 61;
            label15.Text = "Estimated delivery duration";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.Transparent;
            label16.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(408, 263);
            label16.Name = "label16";
            label16.Size = new Size(376, 46);
            label16.TabIndex = 62;
            label16.Text = "Choose the farmer and the destination to see \r\nthe estimate.";
            // 
            // dateTimePickerTimePickup
            // 
            dateTimePickerTimePickup.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerTimePickup.Format = DateTimePickerFormat.Time;
            dateTimePickerTimePickup.Location = new Point(597, 476);
            dateTimePickerTimePickup.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerTimePickup.Name = "dateTimePickerTimePickup";
            dateTimePickerTimePickup.Size = new Size(149, 32);
            dateTimePickerTimePickup.TabIndex = 63;
            // 
            // FrmNewPickup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(899, 608);
            Controls.Add(dateTimePickerTimePickup);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(txtExpectedTravel);
            Controls.Add(label10);
            Controls.Add(dateTimePickerDatePickup);
            Controls.Add(txtSchedulePickupDate);
            Controls.Add(cbAssignedDriver);
            Controls.Add(cbDeliveryDestination);
            Controls.Add(txtPickupLocation);
            Controls.Add(button1);
            Controls.Add(txtRoadDistance);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(cbVehicle);
            Controls.Add(label8);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(cbVegetablePickup);
            Controls.Add(label2);
            Controls.Add(btnLogIn);
            Controls.Add(label1);
            Controls.Add(cbFarmerSupplier);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmNewPickup";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmNewPickup";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox txtRoadDistance;
        private Label label6;
        private Label label7;
        private ComboBox cbVehicle;
        private Label label8;
        private Label label4;
        private Label label5;
        private Label label3;
        private ComboBox cbVegetablePickup;
        private Label label2;
        private Button btnLogIn;
        private Label label1;
        private ComboBox cbFarmerSupplier;
        private TextBox txtPickupLocation;
        private ComboBox cbDeliveryDestination;
        private ComboBox cbAssignedDriver;
        private DateTimePicker dateTimePickerDatePickup;
        private Label txtSchedulePickupDate;
        private TextBox txtExpectedTravel;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private DateTimePicker dateTimePickerTimePickup;
    }
}