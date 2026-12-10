namespace UMA
{
    partial class ucInventory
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            label8 = new Label();
            pnlRejectsToday = new Krypton.Toolkit.KryptonGroup();
            lblKgLoss = new Label();
            lblPriceLoss = new Label();
            label6 = new Label();
            label1 = new Label();
            btnUrgentAction = new Button();
            label4 = new Label();
            lblTotalRiskKg = new Label();
            label10 = new Label();
            label9 = new Label();
            dataGridViewRecentStockActivity = new DataGridView();
            Vegetable = new DataGridViewTextBoxColumn();
            farmerpartner = new DataGridViewTextBoxColumn();
            quantity = new DataGridViewTextBoxColumn();
            batchage = new DataGridViewTextBoxColumn();
            status = new DataGridViewTextBoxColumn();
            pnlSellFirst = new Krypton.Toolkit.KryptonGroup();
            label15 = new Label();
            lblAllActive = new Label();
            lbl43 = new Label();
            label14 = new Label();
            pnlStockPerVegetable = new Krypton.Toolkit.KryptonGroup();
            lblVegetableStatus5 = new Label();
            lblVegetableStatus4 = new Label();
            lblVegetableStatus3 = new Label();
            lblVegetableStatus2 = new Label();
            lblVegetableStatus1 = new Label();
            lblVegetableOnFloor5 = new Label();
            pbar5 = new ProgressBar();
            lblVegetable5 = new Label();
            lblVegetableOnFloor4 = new Label();
            pbar4 = new ProgressBar();
            lblVegetable4 = new Label();
            lblVegetableOnFloor3 = new Label();
            pbar3 = new ProgressBar();
            lblVegetable3 = new Label();
            lblVegetableOnFloor2 = new Label();
            pbar2 = new ProgressBar();
            lblVegetable2 = new Label();
            lblVegetableOnFloor1 = new Label();
            pbar1 = new ProgressBar();
            lblVegetable1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pnlRejectsToday).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlRejectsToday.Panel).BeginInit();
            pnlRejectsToday.Panel.SuspendLayout();
            pnlRejectsToday.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecentStockActivity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlSellFirst).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlSellFirst.Panel).BeginInit();
            pnlSellFirst.Panel.SuspendLayout();
            pnlSellFirst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlStockPerVegetable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlStockPerVegetable.Panel).BeginInit();
            pnlStockPerVegetable.Panel.SuspendLayout();
            pnlStockPerVegetable.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold);
            label8.ForeColor = Color.White;
            label8.Location = new Point(13, 11);
            label8.Name = "label8";
            label8.Size = new Size(191, 28);
            label8.TabIndex = 4;
            label8.Text = "Rejects today (kg)";
            // 
            // pnlRejectsToday
            // 
            pnlRejectsToday.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlRejectsToday.Location = new Point(702, 446);
            // 
            // pnlRejectsToday.Panel
            // 
            pnlRejectsToday.Panel.Controls.Add(lblKgLoss);
            pnlRejectsToday.Panel.Controls.Add(lblPriceLoss);
            pnlRejectsToday.Panel.Controls.Add(label6);
            pnlRejectsToday.Panel.Controls.Add(label8);
            pnlRejectsToday.Panel.Padding = new Padding(5);
            pnlRejectsToday.Size = new Size(365, 184);
            pnlRejectsToday.StateCommon.Back.Color1 = Color.FromArgb(192, 77, 69);
            pnlRejectsToday.StateCommon.Border.Rounding = 10F;
            pnlRejectsToday.TabIndex = 15;
            // 
            // lblKgLoss
            // 
            lblKgLoss.AutoSize = true;
            lblKgLoss.BackColor = Color.Transparent;
            lblKgLoss.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKgLoss.ForeColor = Color.White;
            lblKgLoss.Location = new Point(15, 129);
            lblKgLoss.Name = "lblKgLoss";
            lblKgLoss.Size = new Size(184, 21);
            lblKgLoss.TabIndex = 18;
            lblKgLoss.Text = "No reject records today";
            lblKgLoss.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPriceLoss
            // 
            lblPriceLoss.AutoSize = true;
            lblPriceLoss.BackColor = Color.Transparent;
            lblPriceLoss.Font = new Font("Segoe UI Black", 45F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriceLoss.ForeColor = Color.White;
            lblPriceLoss.Location = new Point(0, 48);
            lblPriceLoss.Name = "lblPriceLoss";
            lblPriceLoss.Size = new Size(163, 81);
            lblPriceLoss.TabIndex = 17;
            lblPriceLoss.Text = "0 kg";
            lblPriceLoss.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(823, 217);
            label6.Name = "label6";
            label6.Size = new Size(56, 13);
            label6.TabIndex = 16;
            label6.Text = "All Active";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 12);
            label1.Name = "label1";
            label1.Size = new Size(215, 54);
            label1.TabIndex = 11;
            label1.Text = "Inventory";
            // 
            // btnUrgentAction
            // 
            btnUrgentAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnUrgentAction.BackColor = Color.FromArgb(192, 77, 69);
            btnUrgentAction.FlatAppearance.BorderSize = 0;
            btnUrgentAction.FlatStyle = FlatStyle.Flat;
            btnUrgentAction.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUrgentAction.ForeColor = Color.White;
            btnUrgentAction.Location = new Point(16, 1155);
            btnUrgentAction.Name = "btnUrgentAction";
            btnUrgentAction.Size = new Size(1396, 34);
            btnUrgentAction.TabIndex = 5;
            btnUrgentAction.Text = "• Urgent Action Required";
            btnUrgentAction.TextAlign = ContentAlignment.MiddleLeft;
            btnUrgentAction.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(11, 14);
            label4.Name = "label4";
            label4.Size = new Size(299, 28);
            label4.TabIndex = 2;
            label4.Text = "Sell First (FIFO Prioritization)";
            // 
            // lblTotalRiskKg
            // 
            lblTotalRiskKg.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalRiskKg.AutoSize = true;
            lblTotalRiskKg.BackColor = Color.Transparent;
            lblTotalRiskKg.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblTotalRiskKg.ForeColor = Color.White;
            lblTotalRiskKg.Location = new Point(1058, 609);
            lblTotalRiskKg.Name = "lblTotalRiskKg";
            lblTotalRiskKg.Size = new Size(115, 15);
            lblTotalRiskKg.TabIndex = 41;
            lblTotalRiskKg.Text = "Total At Risk: 580 kg";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label10.ForeColor = Color.White;
            label10.Location = new Point(11, 609);
            label10.Name = "label10";
            label10.Size = new Size(184, 15);
            label10.TabIndex = 40;
            label10.Text = "✓ 6 batches • 920 kg on the floor";
            // 
            // label9
            // 
            label9.BackColor = Color.WhiteSmoke;
            label9.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(6, 591);
            label9.Name = "label9";
            label9.Size = new Size(652, 1);
            label9.TabIndex = 39;
            // 
            // dataGridViewRecentStockActivity
            // 
            dataGridViewRecentStockActivity.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewRecentStockActivity.BackgroundColor = Color.FromArgb(31, 122, 58);
            dataGridViewRecentStockActivity.BorderStyle = BorderStyle.None;
            dataGridViewRecentStockActivity.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 247, 238);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewRecentStockActivity.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewRecentStockActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRecentStockActivity.Columns.AddRange(new DataGridViewColumn[] { Vegetable, farmerpartner, quantity, batchage, status });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewRecentStockActivity.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewRecentStockActivity.EnableHeadersVisualStyles = false;
            dataGridViewRecentStockActivity.GridColor = Color.Silver;
            dataGridViewRecentStockActivity.Location = new Point(8, 80);
            dataGridViewRecentStockActivity.Name = "dataGridViewRecentStockActivity";
            dataGridViewRecentStockActivity.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewRecentStockActivity.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewRecentStockActivity.RowHeadersVisible = false;
            dataGridViewRecentStockActivity.Size = new Size(650, 495);
            dataGridViewRecentStockActivity.TabIndex = 37;
            // 
            // Vegetable
            // 
            Vegetable.HeaderText = "Vegetable";
            Vegetable.Name = "Vegetable";
            Vegetable.Width = 130;
            // 
            // farmerpartner
            // 
            farmerpartner.HeaderText = "Farmer Partner";
            farmerpartner.Name = "farmerpartner";
            farmerpartner.Width = 130;
            // 
            // quantity
            // 
            quantity.HeaderText = "Quantity";
            quantity.Name = "quantity";
            quantity.Width = 130;
            // 
            // batchage
            // 
            batchage.HeaderText = "Batch Age";
            batchage.Name = "batchage";
            batchage.Width = 130;
            // 
            // status
            // 
            status.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            status.HeaderText = "Status";
            status.Name = "status";
            // 
            // pnlSellFirst
            // 
            pnlSellFirst.Location = new Point(20, 80);
            // 
            // pnlSellFirst.Panel
            // 
            pnlSellFirst.Panel.Controls.Add(label15);
            pnlSellFirst.Panel.Controls.Add(lblTotalRiskKg);
            pnlSellFirst.Panel.Controls.Add(label10);
            pnlSellFirst.Panel.Controls.Add(label9);
            pnlSellFirst.Panel.Controls.Add(dataGridViewRecentStockActivity);
            pnlSellFirst.Panel.Controls.Add(btnUrgentAction);
            pnlSellFirst.Panel.Controls.Add(label4);
            pnlSellFirst.Panel.Padding = new Padding(5);
            pnlSellFirst.Size = new Size(676, 646);
            pnlSellFirst.StateCommon.Back.Color1 = Color.FromArgb(31, 122, 58);
            pnlSellFirst.StateCommon.Border.Rounding = 10F;
            pnlSellFirst.TabIndex = 12;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.Transparent;
            label15.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.White;
            label15.Location = new Point(11, 49);
            label15.Name = "label15";
            label15.Size = new Size(431, 17);
            label15.TabIndex = 42;
            label15.Text = "Produce staged by shelf-life urgency • Auto-computed from intake dates";
            // 
            // lblAllActive
            // 
            lblAllActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAllActive.AutoSize = true;
            lblAllActive.BackColor = Color.Transparent;
            lblAllActive.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAllActive.ForeColor = Color.Black;
            lblAllActive.Location = new Point(619, 212);
            lblAllActive.Name = "lblAllActive";
            lblAllActive.Size = new Size(56, 13);
            lblAllActive.TabIndex = 16;
            lblAllActive.Text = "All Active";
            lblAllActive.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lbl43
            // 
            lbl43.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbl43.AutoSize = true;
            lbl43.BackColor = Color.Transparent;
            lbl43.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl43.ForeColor = Color.Black;
            lbl43.Location = new Point(277, 23);
            lbl43.Name = "lbl43";
            lbl43.Size = new Size(72, 13);
            lbl43.TabIndex = 15;
            lbl43.Text = "Total: 900 kg";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold);
            label14.ForeColor = Color.Black;
            label14.Location = new Point(13, 11);
            label14.Name = "label14";
            label14.Size = new Size(207, 28);
            label14.TabIndex = 4;
            label14.Text = "Stock per vegetable";
            // 
            // pnlStockPerVegetable
            // 
            pnlStockPerVegetable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlStockPerVegetable.Location = new Point(702, 80);
            // 
            // pnlStockPerVegetable.Panel
            // 
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableStatus5);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableStatus4);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableStatus3);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableStatus2);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableStatus1);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableOnFloor5);
            pnlStockPerVegetable.Panel.Controls.Add(pbar5);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetable5);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableOnFloor4);
            pnlStockPerVegetable.Panel.Controls.Add(pbar4);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetable4);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableOnFloor3);
            pnlStockPerVegetable.Panel.Controls.Add(pbar3);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetable3);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableOnFloor2);
            pnlStockPerVegetable.Panel.Controls.Add(pbar2);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetable2);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableOnFloor1);
            pnlStockPerVegetable.Panel.Controls.Add(pbar1);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetable1);
            pnlStockPerVegetable.Panel.Controls.Add(lblAllActive);
            pnlStockPerVegetable.Panel.Controls.Add(lbl43);
            pnlStockPerVegetable.Panel.Controls.Add(label14);
            pnlStockPerVegetable.Panel.Padding = new Padding(5);
            pnlStockPerVegetable.Size = new Size(365, 360);
            pnlStockPerVegetable.StateCommon.Back.Color1 = Color.White;
            pnlStockPerVegetable.StateCommon.Border.Rounding = 10F;
            pnlStockPerVegetable.TabIndex = 13;
            // 
            // lblVegetableStatus5
            // 
            lblVegetableStatus5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVegetableStatus5.AutoSize = true;
            lblVegetableStatus5.BackColor = Color.Transparent;
            lblVegetableStatus5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableStatus5.ForeColor = Color.Black;
            lblVegetableStatus5.Location = new Point(278, 309);
            lblVegetableStatus5.Name = "lblVegetableStatus5";
            lblVegetableStatus5.Size = new Size(60, 17);
            lblVegetableStatus5.TabIndex = 37;
            lblVegetableStatus5.Text = "Available";
            // 
            // lblVegetableStatus4
            // 
            lblVegetableStatus4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVegetableStatus4.AutoSize = true;
            lblVegetableStatus4.BackColor = Color.Transparent;
            lblVegetableStatus4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableStatus4.ForeColor = Color.Black;
            lblVegetableStatus4.Location = new Point(278, 253);
            lblVegetableStatus4.Name = "lblVegetableStatus4";
            lblVegetableStatus4.Size = new Size(60, 17);
            lblVegetableStatus4.TabIndex = 36;
            lblVegetableStatus4.Text = "Available";
            // 
            // lblVegetableStatus3
            // 
            lblVegetableStatus3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVegetableStatus3.AutoSize = true;
            lblVegetableStatus3.BackColor = Color.Transparent;
            lblVegetableStatus3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableStatus3.ForeColor = Color.Black;
            lblVegetableStatus3.Location = new Point(278, 197);
            lblVegetableStatus3.Name = "lblVegetableStatus3";
            lblVegetableStatus3.Size = new Size(60, 17);
            lblVegetableStatus3.TabIndex = 35;
            lblVegetableStatus3.Text = "Available";
            // 
            // lblVegetableStatus2
            // 
            lblVegetableStatus2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVegetableStatus2.AutoSize = true;
            lblVegetableStatus2.BackColor = Color.Transparent;
            lblVegetableStatus2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableStatus2.ForeColor = Color.Black;
            lblVegetableStatus2.Location = new Point(278, 141);
            lblVegetableStatus2.Name = "lblVegetableStatus2";
            lblVegetableStatus2.Size = new Size(60, 17);
            lblVegetableStatus2.TabIndex = 34;
            lblVegetableStatus2.Text = "Available";
            // 
            // lblVegetableStatus1
            // 
            lblVegetableStatus1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVegetableStatus1.AutoSize = true;
            lblVegetableStatus1.BackColor = Color.Transparent;
            lblVegetableStatus1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableStatus1.ForeColor = Color.Black;
            lblVegetableStatus1.Location = new Point(278, 85);
            lblVegetableStatus1.Name = "lblVegetableStatus1";
            lblVegetableStatus1.Size = new Size(60, 17);
            lblVegetableStatus1.TabIndex = 33;
            lblVegetableStatus1.Text = "Available";
            // 
            // lblVegetableOnFloor5
            // 
            lblVegetableOnFloor5.AutoSize = true;
            lblVegetableOnFloor5.BackColor = Color.Transparent;
            lblVegetableOnFloor5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableOnFloor5.ForeColor = Color.Black;
            lblVegetableOnFloor5.Location = new Point(18, 309);
            lblVegetableOnFloor5.Name = "lblVegetableOnFloor5";
            lblVegetableOnFloor5.Size = new Size(136, 17);
            lblVegetableOnFloor5.TabIndex = 32;
            lblVegetableOnFloor5.Text = "2 Batches on the floor";
            // 
            // pbar5
            // 
            pbar5.Location = new Point(18, 296);
            pbar5.Name = "pbar5";
            pbar5.Size = new Size(320, 10);
            pbar5.Style = ProgressBarStyle.Continuous;
            pbar5.TabIndex = 31;
            // 
            // lblVegetable5
            // 
            lblVegetable5.AutoSize = true;
            lblVegetable5.BackColor = Color.Transparent;
            lblVegetable5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblVegetable5.ForeColor = Color.Black;
            lblVegetable5.Location = new Point(18, 276);
            lblVegetable5.Name = "lblVegetable5";
            lblVegetable5.Size = new Size(69, 17);
            lblVegetable5.TabIndex = 30;
            lblVegetable5.Text = "Vegetable";
            // 
            // lblVegetableOnFloor4
            // 
            lblVegetableOnFloor4.AutoSize = true;
            lblVegetableOnFloor4.BackColor = Color.Transparent;
            lblVegetableOnFloor4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableOnFloor4.ForeColor = Color.Black;
            lblVegetableOnFloor4.Location = new Point(18, 253);
            lblVegetableOnFloor4.Name = "lblVegetableOnFloor4";
            lblVegetableOnFloor4.Size = new Size(136, 17);
            lblVegetableOnFloor4.TabIndex = 29;
            lblVegetableOnFloor4.Text = "2 Batches on the floor";
            // 
            // pbar4
            // 
            pbar4.Location = new Point(18, 240);
            pbar4.Name = "pbar4";
            pbar4.Size = new Size(320, 10);
            pbar4.Style = ProgressBarStyle.Continuous;
            pbar4.TabIndex = 28;
            // 
            // lblVegetable4
            // 
            lblVegetable4.AutoSize = true;
            lblVegetable4.BackColor = Color.Transparent;
            lblVegetable4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblVegetable4.ForeColor = Color.Black;
            lblVegetable4.Location = new Point(18, 220);
            lblVegetable4.Name = "lblVegetable4";
            lblVegetable4.Size = new Size(69, 17);
            lblVegetable4.TabIndex = 27;
            lblVegetable4.Text = "Vegetable";
            // 
            // lblVegetableOnFloor3
            // 
            lblVegetableOnFloor3.AutoSize = true;
            lblVegetableOnFloor3.BackColor = Color.Transparent;
            lblVegetableOnFloor3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableOnFloor3.ForeColor = Color.Black;
            lblVegetableOnFloor3.Location = new Point(18, 197);
            lblVegetableOnFloor3.Name = "lblVegetableOnFloor3";
            lblVegetableOnFloor3.Size = new Size(136, 17);
            lblVegetableOnFloor3.TabIndex = 26;
            lblVegetableOnFloor3.Text = "2 Batches on the floor";
            // 
            // pbar3
            // 
            pbar3.Location = new Point(18, 184);
            pbar3.Name = "pbar3";
            pbar3.Size = new Size(320, 10);
            pbar3.Style = ProgressBarStyle.Continuous;
            pbar3.TabIndex = 25;
            // 
            // lblVegetable3
            // 
            lblVegetable3.AutoSize = true;
            lblVegetable3.BackColor = Color.Transparent;
            lblVegetable3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblVegetable3.ForeColor = Color.Black;
            lblVegetable3.Location = new Point(18, 164);
            lblVegetable3.Name = "lblVegetable3";
            lblVegetable3.Size = new Size(69, 17);
            lblVegetable3.TabIndex = 24;
            lblVegetable3.Text = "Vegetable";
            // 
            // lblVegetableOnFloor2
            // 
            lblVegetableOnFloor2.AutoSize = true;
            lblVegetableOnFloor2.BackColor = Color.Transparent;
            lblVegetableOnFloor2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableOnFloor2.ForeColor = Color.Black;
            lblVegetableOnFloor2.Location = new Point(18, 141);
            lblVegetableOnFloor2.Name = "lblVegetableOnFloor2";
            lblVegetableOnFloor2.Size = new Size(136, 17);
            lblVegetableOnFloor2.TabIndex = 23;
            lblVegetableOnFloor2.Text = "2 Batches on the floor";
            // 
            // pbar2
            // 
            pbar2.Location = new Point(18, 128);
            pbar2.Name = "pbar2";
            pbar2.Size = new Size(320, 10);
            pbar2.Style = ProgressBarStyle.Continuous;
            pbar2.TabIndex = 22;
            // 
            // lblVegetable2
            // 
            lblVegetable2.AutoSize = true;
            lblVegetable2.BackColor = Color.Transparent;
            lblVegetable2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblVegetable2.ForeColor = Color.Black;
            lblVegetable2.Location = new Point(18, 108);
            lblVegetable2.Name = "lblVegetable2";
            lblVegetable2.Size = new Size(69, 17);
            lblVegetable2.TabIndex = 21;
            lblVegetable2.Text = "Vegetable";
            // 
            // lblVegetableOnFloor1
            // 
            lblVegetableOnFloor1.AutoSize = true;
            lblVegetableOnFloor1.BackColor = Color.Transparent;
            lblVegetableOnFloor1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableOnFloor1.ForeColor = Color.Black;
            lblVegetableOnFloor1.Location = new Point(18, 85);
            lblVegetableOnFloor1.Name = "lblVegetableOnFloor1";
            lblVegetableOnFloor1.Size = new Size(136, 17);
            lblVegetableOnFloor1.TabIndex = 20;
            lblVegetableOnFloor1.Text = "2 Batches on the floor";
            // 
            // pbar1
            // 
            pbar1.Location = new Point(18, 72);
            pbar1.Name = "pbar1";
            pbar1.Size = new Size(320, 10);
            pbar1.Style = ProgressBarStyle.Continuous;
            pbar1.TabIndex = 19;
            // 
            // lblVegetable1
            // 
            lblVegetable1.AutoSize = true;
            lblVegetable1.BackColor = Color.Transparent;
            lblVegetable1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblVegetable1.ForeColor = Color.Black;
            lblVegetable1.Location = new Point(18, 52);
            lblVegetable1.Name = "lblVegetable1";
            lblVegetable1.Size = new Size(69, 17);
            lblVegetable1.TabIndex = 18;
            lblVegetable1.Text = "Vegetable";
            // 
            // ucInventory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 238);
            Controls.Add(pnlRejectsToday);
            Controls.Add(label1);
            Controls.Add(pnlSellFirst);
            Controls.Add(pnlStockPerVegetable);
            Name = "ucInventory";
            Padding = new Padding(20, 0, 20, 20);
            Size = new Size(1090, 749);
            ((System.ComponentModel.ISupportInitialize)pnlRejectsToday.Panel).EndInit();
            pnlRejectsToday.Panel.ResumeLayout(false);
            pnlRejectsToday.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlRejectsToday).EndInit();
            pnlRejectsToday.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecentStockActivity).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlSellFirst.Panel).EndInit();
            pnlSellFirst.Panel.ResumeLayout(false);
            pnlSellFirst.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlSellFirst).EndInit();
            pnlSellFirst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlStockPerVegetable.Panel).EndInit();
            pnlStockPerVegetable.Panel.ResumeLayout(false);
            pnlStockPerVegetable.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlStockPerVegetable).EndInit();
            pnlStockPerVegetable.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label8;
        private Krypton.Toolkit.KryptonGroup pnlRejectsToday;
        private Label label6;
        private Label label1;
        private Button btnUrgentAction;
        private Label label4;
        private Label lblTotalRiskKg;
        private Label label10;
        private Label label9;
        private DataGridView dataGridViewRecentStockActivity;
        private Krypton.Toolkit.KryptonGroup pnlSellFirst;
        private Label lblAllActive;
        private Label lbl43;
        private Label label14;
        private Krypton.Toolkit.KryptonGroup pnlStockPerVegetable;
        private Label label15;
        private DataGridViewTextBoxColumn Vegetable;
        private DataGridViewTextBoxColumn farmerpartner;
        private DataGridViewTextBoxColumn quantity;
        private DataGridViewTextBoxColumn batchage;
        private DataGridViewTextBoxColumn status;
        private ProgressBar pbar1;
        private Label lblVegetable1;
        private Label lblVegetableStatus5;
        private Label lblVegetableStatus4;
        private Label lblVegetableStatus3;
        private Label lblVegetableStatus2;
        private Label lblVegetableStatus1;
        private Label lblVegetableOnFloor5;
        private ProgressBar pbar5;
        private Label lblVegetable5;
        private Label lblVegetableOnFloor4;
        private ProgressBar pbar4;
        private Label lblVegetable4;
        private Label lblVegetableOnFloor3;
        private ProgressBar pbar3;
        private Label lblVegetable3;
        private Label lblVegetableOnFloor2;
        private ProgressBar pbar2;
        private Label lblVegetable2;
        private Label lblVegetableOnFloor1;
        private Label lblKgLoss;
        private Label lblPriceLoss;
    }
}
