namespace UMA
{
    partial class FrmLogIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogIn));
            label3 = new Label();
            label2 = new Label();
            checkboxShowPassword = new CheckBox();
            btnLogIn = new Button();
            label1 = new Label();
            txtPin = new TextBox();
            cbName = new ComboBox();
            pnlLogo = new Panel();
            SuspendLayout();
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(79, 213);
            label3.Name = "label3";
            label3.Size = new Size(275, 23);
            label3.TabIndex = 15;
            label3.Text = "Pick your name and type your PIN.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(35, 351);
            label2.Name = "label2";
            label2.Size = new Size(38, 23);
            label2.TabIndex = 14;
            label2.Text = "PIN";
            // 
            // checkboxShowPassword
            // 
            checkboxShowPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkboxShowPassword.AutoSize = true;
            checkboxShowPassword.BackColor = Color.Transparent;
            checkboxShowPassword.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkboxShowPassword.Location = new Point(282, 351);
            checkboxShowPassword.Margin = new Padding(3, 4, 3, 4);
            checkboxShowPassword.Name = "checkboxShowPassword";
            checkboxShowPassword.RightToLeft = RightToLeft.Yes;
            checkboxShowPassword.Size = new Size(126, 23);
            checkboxShowPassword.TabIndex = 13;
            checkboxShowPassword.Text = "Show Password";
            checkboxShowPassword.UseVisualStyleBackColor = false;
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
            btnLogIn.Location = new Point(31, 441);
            btnLogIn.Margin = new Padding(3, 4, 3, 4);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(377, 47);
            btnLogIn.TabIndex = 12;
            btnLogIn.Text = "Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 268);
            label1.Name = "label1";
            label1.Size = new Size(57, 23);
            label1.TabIndex = 11;
            label1.Text = "Name";
            // 
            // txtPin
            // 
            txtPin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPin.BackColor = Color.White;
            txtPin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPin.Location = new Point(31, 379);
            txtPin.Margin = new Padding(3, 4, 3, 4);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(377, 29);
            txtPin.TabIndex = 10;
            // 
            // cbName
            // 
            cbName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbName.BackColor = Color.White;
            cbName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbName.FormattingEnabled = true;
            cbName.Location = new Point(31, 296);
            cbName.Margin = new Padding(3, 4, 3, 4);
            cbName.Name = "cbName";
            cbName.Size = new Size(377, 33);
            cbName.TabIndex = 9;
            // 
            // pnlLogo
            // 
            pnlLogo.BackgroundImage = Properties.Resources.Logo_Uma_Log_In;
            pnlLogo.BackgroundImageLayout = ImageLayout.None;
            pnlLogo.Location = new Point(151, 39);
            pnlLogo.Margin = new Padding(3, 4, 3, 4);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(121, 117);
            pnlLogo.TabIndex = 8;
            // 
            // FrmLogIn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 238);
            ClientSize = new Size(437, 513);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(checkboxShowPassword);
            Controls.Add(btnLogIn);
            Controls.Add(label1);
            Controls.Add(txtPin);
            Controls.Add(cbName);
            Controls.Add(pnlLogo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MaximumSize = new Size(455, 560);
            MinimumSize = new Size(455, 560);
            Name = "FrmLogIn";
            Padding = new Padding(2, 3, 2, 3);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Log In";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label label2;
        private CheckBox checkboxShowPassword;
        private Button btnLogIn;
        private Label label1;
        private TextBox txtPin;
        private ComboBox cbName;
        private Panel pnlLogo;
    }
}