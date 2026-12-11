namespace UMA
{
    partial class FrmStockIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmStockIn));
            btnLogIn = new Button();
            label1 = new Label();
            txtQuantity = new TextBox();
            cbFarmer = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            cbVegetable = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            cbReceivedBy = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            cbQualityGrade = new ComboBox();
            label8 = new Label();
            txtPricePerKg = new TextBox();
            dateTimePickerDateReceived = new DateTimePicker();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnLogIn
            // 
            btnLogIn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnLogIn.BackColor = Color.FromArgb(27, 122, 68);
            btnLogIn.FlatAppearance.BorderColor = Color.FromArgb(27, 122, 68);
            btnLogIn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 79, 41);
            btnLogIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 101, 52);
            btnLogIn.FlatStyle = FlatStyle.Flat;
            btnLogIn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogIn.ForeColor = Color.White;
            btnLogIn.Location = new Point(294, 599);
            btnLogIn.Margin = new Padding(3, 4, 3, 4);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(114, 47);
            btnLogIn.TabIndex = 16;
            btnLogIn.Text = "Save";
            btnLogIn.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 73);
            label1.Name = "label1";
            label1.Size = new Size(66, 23);
            label1.TabIndex = 15;
            label1.Text = "Farmer";
            // 
            // txtQuantity
            // 
            txtQuantity.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtQuantity.BackColor = Color.White;
            txtQuantity.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQuantity.Location = new Point(31, 395);
            txtQuantity.Margin = new Padding(3, 4, 3, 4);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(377, 32);
            txtQuantity.TabIndex = 14;
            // 
            // cbFarmer
            // 
            cbFarmer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbFarmer.BackColor = Color.White;
            cbFarmer.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbFarmer.FormattingEnabled = true;
            cbFarmer.Location = new Point(31, 100);
            cbFarmer.Margin = new Padding(3, 4, 3, 4);
            cbFarmer.Name = "cbFarmer";
            cbFarmer.Size = new Size(377, 33);
            cbFarmer.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 16);
            label2.Name = "label2";
            label2.Size = new Size(114, 35);
            label2.TabIndex = 17;
            label2.Text = "Stock In";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(31, 147);
            label3.Name = "label3";
            label3.Size = new Size(90, 23);
            label3.TabIndex = 19;
            label3.Text = "Vegetable";
            // 
            // cbVegetable
            // 
            cbVegetable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbVegetable.BackColor = Color.White;
            cbVegetable.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbVegetable.FormattingEnabled = true;
            cbVegetable.Location = new Point(31, 173);
            cbVegetable.Margin = new Padding(3, 4, 3, 4);
            cbVegetable.Name = "cbVegetable";
            cbVegetable.Size = new Size(377, 33);
            cbVegetable.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(31, 293);
            label4.Name = "label4";
            label4.Size = new Size(120, 23);
            label4.TabIndex = 23;
            label4.Text = "Date received";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(31, 220);
            label5.Name = "label5";
            label5.Size = new Size(111, 23);
            label5.TabIndex = 21;
            label5.Text = "Received by:";
            // 
            // cbReceivedBy
            // 
            cbReceivedBy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbReceivedBy.BackColor = Color.White;
            cbReceivedBy.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbReceivedBy.FormattingEnabled = true;
            cbReceivedBy.Location = new Point(31, 247);
            cbReceivedBy.Margin = new Padding(3, 4, 3, 4);
            cbReceivedBy.Name = "cbReceivedBy";
            cbReceivedBy.Size = new Size(377, 33);
            cbReceivedBy.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(31, 513);
            label6.Name = "label6";
            label6.Size = new Size(135, 23);
            label6.TabIndex = 29;
            label6.Text = "Price per kg (₱)";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(31, 440);
            label7.Name = "label7";
            label7.Size = new Size(120, 23);
            label7.TabIndex = 27;
            label7.Text = "Quality grade";
            // 
            // cbQualityGrade
            // 
            cbQualityGrade.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbQualityGrade.BackColor = Color.White;
            cbQualityGrade.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbQualityGrade.FormattingEnabled = true;
            cbQualityGrade.Location = new Point(31, 467);
            cbQualityGrade.Margin = new Padding(3, 4, 3, 4);
            cbQualityGrade.Name = "cbQualityGrade";
            cbQualityGrade.Size = new Size(377, 33);
            cbQualityGrade.TabIndex = 26;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(31, 367);
            label8.Name = "label8";
            label8.Size = new Size(118, 23);
            label8.TabIndex = 25;
            label8.Text = "Quantity (kg)";
            // 
            // txtPricePerKg
            // 
            txtPricePerKg.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPricePerKg.BackColor = Color.White;
            txtPricePerKg.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPricePerKg.Location = new Point(31, 541);
            txtPricePerKg.Margin = new Padding(3, 4, 3, 4);
            txtPricePerKg.Name = "txtPricePerKg";
            txtPricePerKg.Size = new Size(377, 32);
            txtPricePerKg.TabIndex = 30;
            // 
            // dateTimePickerDateReceived
            // 
            dateTimePickerDateReceived.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDateReceived.Format = DateTimePickerFormat.Short;
            dateTimePickerDateReceived.Location = new Point(31, 321);
            dateTimePickerDateReceived.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerDateReceived.Name = "dateTimePickerDateReceived";
            dateTimePickerDateReceived.Size = new Size(377, 32);
            dateTimePickerDateReceived.TabIndex = 31;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = Color.WhiteSmoke;
            button1.FlatAppearance.BorderColor = Color.FromArgb(27, 122, 68);
            button1.FlatAppearance.MouseDownBackColor = Color.Silver;
            button1.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(173, 599);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(114, 47);
            button1.TabIndex = 32;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = false;
            // 
            // FrmStockIn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(437, 653);
            Controls.Add(button1);
            Controls.Add(dateTimePickerDateReceived);
            Controls.Add(txtPricePerKg);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(cbQualityGrade);
            Controls.Add(label8);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(cbReceivedBy);
            Controls.Add(label3);
            Controls.Add(cbVegetable);
            Controls.Add(label2);
            Controls.Add(btnLogIn);
            Controls.Add(label1);
            Controls.Add(txtQuantity);
            Controls.Add(cbFarmer);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximumSize = new Size(455, 700);
            MinimumSize = new Size(455, 700);
            Name = "FrmStockIn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StockIn";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogIn;
        private Label label1;
        private TextBox txtQuantity;
        private ComboBox cbFarmer;
        private Label label2;
        private Label label3;
        private ComboBox cbVegetable;
        private Label label4;
        private Label label5;
        private ComboBox cbReceivedBy;
        private Label label6;
        private Label label7;
        private ComboBox cbQualityGrade;
        private Label label8;
        private TextBox txtPricePerKg;
        private DateTimePicker dateTimePickerDateReceived;
        private Button button1;
    }
}