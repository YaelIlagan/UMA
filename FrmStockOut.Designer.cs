namespace UMA
{
    partial class FrmStockOut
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
            button1 = new Button();
            dateTimePickerDateSold = new DateTimePicker();
            txtPricePerKg = new TextBox();
            label6 = new Label();
            label8 = new Label();
            label4 = new Label();
            label5 = new Label();
            cbHandledBy = new ComboBox();
            label3 = new Label();
            cbBuyer = new ComboBox();
            label2 = new Label();
            btnLogIn = new Button();
            label1 = new Label();
            txtQuantity = new TextBox();
            cbVegetable = new ComboBox();
            SuspendLayout();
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
            button1.Location = new Point(151, 392);
            button1.Name = "button1";
            button1.Size = new Size(100, 35);
            button1.TabIndex = 49;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = false;
            // 
            // dateTimePickerDateSold
            // 
            dateTimePickerDateSold.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDateSold.Format = DateTimePickerFormat.Short;
            dateTimePickerDateSold.Location = new Point(27, 241);
            dateTimePickerDateSold.Name = "dateTimePickerDateSold";
            dateTimePickerDateSold.Size = new Size(330, 27);
            dateTimePickerDateSold.TabIndex = 48;
            // 
            // txtPricePerKg
            // 
            txtPricePerKg.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPricePerKg.BackColor = Color.White;
            txtPricePerKg.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPricePerKg.Location = new Point(27, 351);
            txtPricePerKg.Name = "txtPricePerKg";
            txtPricePerKg.Size = new Size(330, 27);
            txtPricePerKg.TabIndex = 47;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(27, 330);
            label6.Name = "label6";
            label6.Size = new Size(103, 17);
            label6.TabIndex = 46;
            label6.Text = "Price per kg (₱)";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(27, 275);
            label8.Name = "label8";
            label8.Size = new Size(91, 17);
            label8.TabIndex = 43;
            label8.Text = "Quantity (kg)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(27, 220);
            label4.Name = "label4";
            label4.Size = new Size(67, 17);
            label4.TabIndex = 42;
            label4.Text = "Date sold";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(27, 165);
            label5.Name = "label5";
            label5.Size = new Size(83, 17);
            label5.TabIndex = 41;
            label5.Text = "Handled by:";
            // 
            // cbHandledBy
            // 
            cbHandledBy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbHandledBy.BackColor = Color.White;
            cbHandledBy.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbHandledBy.FormattingEnabled = true;
            cbHandledBy.Location = new Point(27, 185);
            cbHandledBy.Name = "cbHandledBy";
            cbHandledBy.Size = new Size(330, 28);
            cbHandledBy.TabIndex = 40;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 110);
            label3.Name = "label3";
            label3.Size = new Size(43, 17);
            label3.TabIndex = 39;
            label3.Text = "Buyer";
            // 
            // cbBuyer
            // 
            cbBuyer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbBuyer.BackColor = Color.White;
            cbBuyer.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbBuyer.FormattingEnabled = true;
            cbBuyer.Location = new Point(27, 130);
            cbBuyer.Name = "cbBuyer";
            cbBuyer.Size = new Size(330, 28);
            cbBuyer.TabIndex = 38;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 12);
            label2.Name = "label2";
            label2.Size = new Size(108, 28);
            label2.TabIndex = 37;
            label2.Text = "Stock Out";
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
            btnLogIn.Location = new Point(257, 392);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(100, 35);
            btnLogIn.TabIndex = 36;
            btnLogIn.Text = "Save";
            btnLogIn.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 55);
            label1.Name = "label1";
            label1.Size = new Size(69, 17);
            label1.TabIndex = 35;
            label1.Text = "Vegetable";
            // 
            // txtQuantity
            // 
            txtQuantity.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtQuantity.BackColor = Color.White;
            txtQuantity.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQuantity.Location = new Point(27, 296);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(330, 27);
            txtQuantity.TabIndex = 34;
            // 
            // cbVegetable
            // 
            cbVegetable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbVegetable.BackColor = Color.White;
            cbVegetable.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbVegetable.FormattingEnabled = true;
            cbVegetable.Location = new Point(27, 75);
            cbVegetable.Name = "cbVegetable";
            cbVegetable.Size = new Size(330, 28);
            cbVegetable.TabIndex = 33;
            // 
            // FrmStockOut
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(384, 444);
            Controls.Add(button1);
            Controls.Add(dateTimePickerDateSold);
            Controls.Add(txtPricePerKg);
            Controls.Add(label6);
            Controls.Add(label8);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(cbHandledBy);
            Controls.Add(label3);
            Controls.Add(cbBuyer);
            Controls.Add(label2);
            Controls.Add(btnLogIn);
            Controls.Add(label1);
            Controls.Add(txtQuantity);
            Controls.Add(cbVegetable);
            Location = new Point(400, 483);
            MaximumSize = new Size(400, 483);
            Name = "FrmStockOut";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stock Out";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private DateTimePicker dateTimePickerDateSold;
        private TextBox txtPricePerKg;
        private Label label6;
        private Label label8;
        private Label label4;
        private Label label5;
        private ComboBox cbHandledBy;
        private Label label3;
        private ComboBox cbBuyer;
        private Label label2;
        private Button btnLogIn;
        private Label label1;
        private TextBox txtQuantity;
        private ComboBox cbVegetable;
    }
}