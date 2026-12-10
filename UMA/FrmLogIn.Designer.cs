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
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(88, 160);
            label3.Name = "label3";
            label3.Size = new Size(208, 17);
            label3.TabIndex = 15;
            label3.Text = "Pick your name and type your PIN.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 263);
            label2.Name = "label2";
            label2.Size = new Size(30, 17);
            label2.TabIndex = 14;
            label2.Text = "PIN";
            // 
            // checkboxShowPassword
            // 
            checkboxShowPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkboxShowPassword.AutoSize = true;
            checkboxShowPassword.BackColor = Color.Transparent;
            checkboxShowPassword.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkboxShowPassword.Location = new Point(250, 263);
            checkboxShowPassword.Name = "checkboxShowPassword";
            checkboxShowPassword.RightToLeft = RightToLeft.Yes;
            checkboxShowPassword.Size = new Size(107, 17);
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
            btnLogIn.Location = new Point(27, 331);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(330, 35);
            btnLogIn.TabIndex = 12;
            btnLogIn.Text = "Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 201);
            label1.Name = "label1";
            label1.Size = new Size(44, 17);
            label1.TabIndex = 11;
            label1.Text = "Name";
            // 
            // txtPin
            // 
            txtPin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPin.BackColor = Color.White;
            txtPin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPin.Location = new Point(27, 284);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(330, 25);
            txtPin.TabIndex = 10;
            // 
            // cbName
            // 
            cbName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbName.BackColor = Color.White;
            cbName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbName.FormattingEnabled = true;
            cbName.Location = new Point(27, 222);
            cbName.Name = "cbName";
            cbName.Size = new Size(330, 28);
            cbName.TabIndex = 9;
            // 
            // pnlLogo
            // 
            pnlLogo.BackgroundImage = Properties.Resources.Logo_Uma_Log_In;
            pnlLogo.BackgroundImageLayout = ImageLayout.None;
            pnlLogo.Location = new Point(132, 29);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(120, 119);
            pnlLogo.TabIndex = 8;
            // 
            // FrmLogIn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 238);
            ClientSize = new Size(384, 393);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(checkboxShowPassword);
            Controls.Add(btnLogIn);
            Controls.Add(label1);
            Controls.Add(txtPin);
            Controls.Add(cbName);
            Controls.Add(pnlLogo);
            MaximizeBox = false;
            MaximumSize = new Size(400, 432);
            MinimumSize = new Size(400, 432);
            Name = "FrmLogIn";
            Padding = new Padding(2, 2, 2, 2);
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