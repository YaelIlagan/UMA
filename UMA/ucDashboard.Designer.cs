using Krypton.Toolkit;

namespace UMA
{
    partial class ucDashboard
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
            label1 = new Label();
            pnlSpoilage = new KryptonGroup();
            btnUrgentAction = new Button();
            lblKgLoss = new Label();
            lblPriceLoss = new Label();
            label4 = new Label();
            pnlRecentActivity = new KryptonGroup();
            dataGridViewRecentStockActivity = new DataGridView();
            Item = new DataGridViewTextBoxColumn();
            Type = new DataGridViewTextBoxColumn();
            Weight = new DataGridViewTextBoxColumn();
            Date = new DataGridViewTextBoxColumn();
            label2 = new Label();
            pnlStockPerVegetable = new KryptonGroup();
            lblInventory = new Label();
            lblVegetableInBay = new Label();
            pbar4 = new ProgressBar();
            lblVegetable4 = new Label();
            pbar3 = new ProgressBar();
            lblVegetable3 = new Label();
            pbar2 = new ProgressBar();
            lblVegetable2 = new Label();
            pbar1 = new ProgressBar();
            lblVegetable1 = new Label();
            lblKgActive = new Label();
            label3 = new Label();
            pnlTopFarmers = new KryptonGroup();
            lblAllActive = new Label();
            lblTotalDeliveries = new Label();
            kryptonGroup3 = new KryptonGroup();
            lblTop3FarmerKG = new Label();
            lblTop3FarmerAddress = new Label();
            lblTop3Farmer = new Label();
            label19 = new Label();
            kryptonGroup2 = new KryptonGroup();
            lblTop2FarmerKG = new Label();
            lblTop2FarmerAddress = new Label();
            lblTop2Farmer = new Label();
            label18 = new Label();
            kryptonGroup1 = new KryptonGroup();
            lblTop1FarmerKG = new Label();
            label17 = new Label();
            lblTop1FarmerAddress = new Label();
            lblTop1Farmer = new Label();
            label14 = new Label();
            btnNewMovement = new Button();
            dateTimePickerDashboard = new DateTimePicker();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pnlSpoilage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlSpoilage.Panel).BeginInit();
            pnlSpoilage.Panel.SuspendLayout();
            pnlSpoilage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlRecentActivity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlRecentActivity.Panel).BeginInit();
            pnlRecentActivity.Panel.SuspendLayout();
            pnlRecentActivity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecentStockActivity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlStockPerVegetable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlStockPerVegetable.Panel).BeginInit();
            pnlStockPerVegetable.Panel.SuspendLayout();
            pnlStockPerVegetable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlTopFarmers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlTopFarmers.Panel).BeginInit();
            pnlTopFarmers.Panel.SuspendLayout();
            pnlTopFarmers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroup3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonGroup3.Panel).BeginInit();
            kryptonGroup3.Panel.SuspendLayout();
            kryptonGroup3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroup2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonGroup2.Panel).BeginInit();
            kryptonGroup2.Panel.SuspendLayout();
            kryptonGroup2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroup1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonGroup1.Panel).BeginInit();
            kryptonGroup1.Panel.SuspendLayout();
            kryptonGroup1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 16);
            label1.Name = "label1";
            label1.Size = new Size(296, 67);
            label1.TabIndex = 0;
            label1.Text = "Dashboard";
            // 
            // pnlSpoilage
            // 
            pnlSpoilage.Location = new Point(23, 107);
            pnlSpoilage.Margin = new Padding(3, 4, 3, 4);
            // 
            // pnlSpoilage.Panel
            // 
            pnlSpoilage.Panel.Controls.Add(btnUrgentAction);
            pnlSpoilage.Panel.Controls.Add(lblKgLoss);
            pnlSpoilage.Panel.Controls.Add(lblPriceLoss);
            pnlSpoilage.Panel.Controls.Add(label4);
            pnlSpoilage.Panel.Padding = new Padding(6, 7, 6, 7);
            pnlSpoilage.Size = new Size(457, 320);
            pnlSpoilage.StateCommon.Back.Color1 = Color.FromArgb(174, 41, 32);
            pnlSpoilage.StateCommon.Border.Rounding = 10F;
            pnlSpoilage.TabIndex = 1;
            // 
            // btnUrgentAction
            // 
            btnUrgentAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnUrgentAction.BackColor = Color.FromArgb(192, 77, 69);
            btnUrgentAction.FlatAppearance.BorderSize = 0;
            btnUrgentAction.FlatStyle = FlatStyle.Flat;
            btnUrgentAction.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUrgentAction.ForeColor = Color.White;
            btnUrgentAction.Location = new Point(9, 256);
            btnUrgentAction.Margin = new Padding(3, 4, 3, 4);
            btnUrgentAction.Name = "btnUrgentAction";
            btnUrgentAction.Size = new Size(431, 45);
            btnUrgentAction.TabIndex = 5;
            btnUrgentAction.Text = "• Urgent Action Required";
            btnUrgentAction.TextAlign = ContentAlignment.MiddleLeft;
            btnUrgentAction.UseVisualStyleBackColor = false;
            // 
            // lblKgLoss
            // 
            lblKgLoss.AutoSize = true;
            lblKgLoss.BackColor = Color.Transparent;
            lblKgLoss.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKgLoss.ForeColor = Color.White;
            lblKgLoss.Location = new Point(13, 173);
            lblKgLoss.Name = "lblKgLoss";
            lblKgLoss.Size = new Size(82, 28);
            lblKgLoss.TabIndex = 4;
            lblKgLoss.Text = "Kg Loss";
            lblKgLoss.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPriceLoss
            // 
            lblPriceLoss.AutoSize = true;
            lblPriceLoss.BackColor = Color.Transparent;
            lblPriceLoss.Font = new Font("Segoe UI Black", 45F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriceLoss.ForeColor = Color.White;
            lblPriceLoss.Location = new Point(-5, 65);
            lblPriceLoss.Name = "lblPriceLoss";
            lblPriceLoss.Size = new Size(282, 100);
            lblPriceLoss.TabIndex = 3;
            lblPriceLoss.Text = "10,000";
            lblPriceLoss.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(9, 8);
            label4.Name = "label4";
            label4.Size = new Size(334, 35);
            label4.TabIndex = 2;
            label4.Text = "Lost to spoilage this week";
            // 
            // pnlRecentActivity
            // 
            pnlRecentActivity.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlRecentActivity.Location = new Point(24, 448);
            pnlRecentActivity.Margin = new Padding(3, 4, 3, 4);
            // 
            // pnlRecentActivity.Panel
            // 
            pnlRecentActivity.Panel.Controls.Add(dataGridViewRecentStockActivity);
            pnlRecentActivity.Panel.Controls.Add(label2);
            pnlRecentActivity.Panel.Padding = new Padding(6, 7, 6, 7);
            pnlRecentActivity.Size = new Size(1195, 520);
            pnlRecentActivity.StateCommon.Back.Color1 = Color.White;
            pnlRecentActivity.StateCommon.Border.Rounding = 10F;
            pnlRecentActivity.TabIndex = 2;
            // 
            // dataGridViewRecentStockActivity
            // 
            dataGridViewRecentStockActivity.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewRecentStockActivity.BackgroundColor = Color.White;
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
            dataGridViewRecentStockActivity.Columns.AddRange(new DataGridViewColumn[] { Item, Type, Weight, Date });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewRecentStockActivity.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewRecentStockActivity.EnableHeadersVisualStyles = false;
            dataGridViewRecentStockActivity.GridColor = Color.Silver;
            dataGridViewRecentStockActivity.Location = new Point(9, 65);
            dataGridViewRecentStockActivity.Margin = new Padding(3, 4, 3, 4);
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
            dataGridViewRecentStockActivity.RowHeadersWidth = 51;
            dataGridViewRecentStockActivity.Size = new Size(1169, 228);
            dataGridViewRecentStockActivity.TabIndex = 36;
            // 
            // Item
            // 
            Item.HeaderText = "Item";
            Item.MinimumWidth = 6;
            Item.Name = "Item";
            Item.Width = 250;
            // 
            // Type
            // 
            Type.HeaderText = "Type";
            Type.MinimumWidth = 6;
            Type.Name = "Type";
            Type.Width = 250;
            // 
            // Weight
            // 
            Weight.HeaderText = "Weight";
            Weight.MinimumWidth = 6;
            Weight.Name = "Weight";
            Weight.Width = 250;
            // 
            // Date
            // 
            Date.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Date.HeaderText = "Date";
            Date.MinimumWidth = 6;
            Date.Name = "Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(11, 13);
            label2.Name = "label2";
            label2.Size = new Size(275, 35);
            label2.TabIndex = 1;
            label2.Text = "Recent Stock Activity";
            // 
            // pnlStockPerVegetable
            // 
            pnlStockPerVegetable.Location = new Point(487, 107);
            pnlStockPerVegetable.Margin = new Padding(3, 4, 3, 4);
            // 
            // pnlStockPerVegetable.Panel
            // 
            pnlStockPerVegetable.Panel.Controls.Add(lblInventory);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetableInBay);
            pnlStockPerVegetable.Panel.Controls.Add(pbar4);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetable4);
            pnlStockPerVegetable.Panel.Controls.Add(pbar3);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetable3);
            pnlStockPerVegetable.Panel.Controls.Add(pbar2);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetable2);
            pnlStockPerVegetable.Panel.Controls.Add(pbar1);
            pnlStockPerVegetable.Panel.Controls.Add(lblVegetable1);
            pnlStockPerVegetable.Panel.Controls.Add(lblKgActive);
            pnlStockPerVegetable.Panel.Controls.Add(label3);
            pnlStockPerVegetable.Size = new Size(389, 320);
            pnlStockPerVegetable.StateCommon.Back.Color1 = Color.White;
            pnlStockPerVegetable.StateCommon.Border.Rounding = 10F;
            pnlStockPerVegetable.TabIndex = 3;
            // 
            // lblInventory
            // 
            lblInventory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblInventory.AutoSize = true;
            lblInventory.BackColor = Color.Transparent;
            lblInventory.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInventory.ForeColor = Color.Black;
            lblInventory.Location = new Point(309, 276);
            lblInventory.Name = "lblInventory";
            lblInventory.Size = new Size(74, 19);
            lblInventory.TabIndex = 15;
            lblInventory.Text = "Inventory";
            lblInventory.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblVegetableInBay
            // 
            lblVegetableInBay.AutoSize = true;
            lblVegetableInBay.BackColor = Color.Transparent;
            lblVegetableInBay.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVegetableInBay.ForeColor = Color.Black;
            lblVegetableInBay.Location = new Point(11, 276);
            lblVegetableInBay.Name = "lblVegetableInBay";
            lblVegetableInBay.Size = new Size(122, 19);
            lblVegetableInBay.TabIndex = 14;
            lblVegetableInBay.Text = "4 Vegetable in bay";
            // 
            // pbar4
            // 
            pbar4.Location = new Point(17, 244);
            pbar4.Margin = new Padding(3, 4, 3, 4);
            pbar4.Name = "pbar4";
            pbar4.Size = new Size(343, 13);
            pbar4.Style = ProgressBarStyle.Continuous;
            pbar4.TabIndex = 13;
            // 
            // lblVegetable4
            // 
            lblVegetable4.AutoSize = true;
            lblVegetable4.BackColor = Color.Transparent;
            lblVegetable4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblVegetable4.ForeColor = Color.Black;
            lblVegetable4.Location = new Point(17, 217);
            lblVegetable4.Name = "lblVegetable4";
            lblVegetable4.Size = new Size(90, 23);
            lblVegetable4.TabIndex = 12;
            lblVegetable4.Text = "Vegetable";
            // 
            // pbar3
            // 
            pbar3.Location = new Point(17, 191);
            pbar3.Margin = new Padding(3, 4, 3, 4);
            pbar3.Name = "pbar3";
            pbar3.Size = new Size(343, 13);
            pbar3.Style = ProgressBarStyle.Continuous;
            pbar3.TabIndex = 11;
            // 
            // lblVegetable3
            // 
            lblVegetable3.AutoSize = true;
            lblVegetable3.BackColor = Color.Transparent;
            lblVegetable3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblVegetable3.ForeColor = Color.Black;
            lblVegetable3.Location = new Point(17, 164);
            lblVegetable3.Name = "lblVegetable3";
            lblVegetable3.Size = new Size(90, 23);
            lblVegetable3.TabIndex = 10;
            lblVegetable3.Text = "Vegetable";
            // 
            // pbar2
            // 
            pbar2.Location = new Point(17, 137);
            pbar2.Margin = new Padding(3, 4, 3, 4);
            pbar2.Name = "pbar2";
            pbar2.Size = new Size(343, 13);
            pbar2.Style = ProgressBarStyle.Continuous;
            pbar2.TabIndex = 9;
            // 
            // lblVegetable2
            // 
            lblVegetable2.AutoSize = true;
            lblVegetable2.BackColor = Color.Transparent;
            lblVegetable2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblVegetable2.ForeColor = Color.Black;
            lblVegetable2.Location = new Point(17, 111);
            lblVegetable2.Name = "lblVegetable2";
            lblVegetable2.Size = new Size(90, 23);
            lblVegetable2.TabIndex = 8;
            lblVegetable2.Text = "Vegetable";
            // 
            // pbar1
            // 
            pbar1.Location = new Point(17, 84);
            pbar1.Margin = new Padding(3, 4, 3, 4);
            pbar1.Name = "pbar1";
            pbar1.Size = new Size(343, 13);
            pbar1.Style = ProgressBarStyle.Continuous;
            pbar1.TabIndex = 7;
            // 
            // lblVegetable1
            // 
            lblVegetable1.AutoSize = true;
            lblVegetable1.BackColor = Color.Transparent;
            lblVegetable1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblVegetable1.ForeColor = Color.Black;
            lblVegetable1.Location = new Point(17, 57);
            lblVegetable1.Name = "lblVegetable1";
            lblVegetable1.Size = new Size(90, 23);
            lblVegetable1.TabIndex = 6;
            lblVegetable1.Text = "Vegetable";
            // 
            // lblKgActive
            // 
            lblKgActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKgActive.AutoSize = true;
            lblKgActive.BackColor = Color.Transparent;
            lblKgActive.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKgActive.ForeColor = Color.Black;
            lblKgActive.ImageAlign = ContentAlignment.MiddleRight;
            lblKgActive.Location = new Point(293, 23);
            lblKgActive.Name = "lblKgActive";
            lblKgActive.Size = new Size(87, 19);
            lblKgActive.TabIndex = 5;
            lblKgActive.Text = "0 KG ACTIVE";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(9, 7);
            label3.Name = "label3";
            label3.Size = new Size(261, 35);
            label3.TabIndex = 3;
            label3.Text = "Stock Per Vegetable";
            // 
            // pnlTopFarmers
            // 
            pnlTopFarmers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTopFarmers.Location = new Point(882, 107);
            pnlTopFarmers.Margin = new Padding(3, 4, 3, 4);
            // 
            // pnlTopFarmers.Panel
            // 
            pnlTopFarmers.Panel.Controls.Add(lblAllActive);
            pnlTopFarmers.Panel.Controls.Add(lblTotalDeliveries);
            pnlTopFarmers.Panel.Controls.Add(kryptonGroup3);
            pnlTopFarmers.Panel.Controls.Add(kryptonGroup2);
            pnlTopFarmers.Panel.Controls.Add(kryptonGroup1);
            pnlTopFarmers.Panel.Controls.Add(label14);
            pnlTopFarmers.Panel.Padding = new Padding(6, 7, 6, 7);
            pnlTopFarmers.Size = new Size(337, 320);
            pnlTopFarmers.StateCommon.Back.Color1 = Color.FromArgb(246, 243, 235);
            pnlTopFarmers.StateCommon.Border.Rounding = 10F;
            pnlTopFarmers.TabIndex = 4;
            // 
            // lblAllActive
            // 
            lblAllActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAllActive.AutoSize = true;
            lblAllActive.BackColor = Color.Transparent;
            lblAllActive.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAllActive.ForeColor = Color.Black;
            lblAllActive.Location = new Point(244, 276);
            lblAllActive.Name = "lblAllActive";
            lblAllActive.Size = new Size(73, 19);
            lblAllActive.TabIndex = 16;
            lblAllActive.Text = "All Active";
            lblAllActive.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalDeliveries
            // 
            lblTotalDeliveries.AutoSize = true;
            lblTotalDeliveries.BackColor = Color.Transparent;
            lblTotalDeliveries.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalDeliveries.ForeColor = Color.Black;
            lblTotalDeliveries.Location = new Point(15, 276);
            lblTotalDeliveries.Name = "lblTotalDeliveries";
            lblTotalDeliveries.Size = new Size(103, 19);
            lblTotalDeliveries.TabIndex = 15;
            lblTotalDeliveries.Text = "Total Deliveries:";
            // 
            // kryptonGroup3
            // 
            kryptonGroup3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            kryptonGroup3.Location = new Point(9, 200);
            kryptonGroup3.Margin = new Padding(3, 4, 3, 4);
            // 
            // kryptonGroup3.Panel
            // 
            kryptonGroup3.Panel.Controls.Add(lblTop3FarmerKG);
            kryptonGroup3.Panel.Controls.Add(lblTop3FarmerAddress);
            kryptonGroup3.Panel.Controls.Add(lblTop3Farmer);
            kryptonGroup3.Panel.Controls.Add(label19);
            kryptonGroup3.Panel.Padding = new Padding(2, 3, 2, 3);
            kryptonGroup3.Size = new Size(311, 61);
            kryptonGroup3.StateCommon.Back.Color1 = Color.White;
            kryptonGroup3.StateCommon.Border.Rounding = 10F;
            kryptonGroup3.TabIndex = 7;
            // 
            // lblTop3FarmerKG
            // 
            lblTop3FarmerKG.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTop3FarmerKG.AutoSize = true;
            lblTop3FarmerKG.BackColor = Color.Transparent;
            lblTop3FarmerKG.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTop3FarmerKG.ForeColor = Color.Black;
            lblTop3FarmerKG.Location = new Point(240, 13);
            lblTop3FarmerKG.Name = "lblTop3FarmerKG";
            lblTop3FarmerKG.Size = new Size(68, 23);
            lblTop3FarmerKG.TabIndex = 11;
            lblTop3FarmerKG.Text = "800 KG";
            lblTop3FarmerKG.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTop3FarmerAddress
            // 
            lblTop3FarmerAddress.AutoSize = true;
            lblTop3FarmerAddress.BackColor = Color.Transparent;
            lblTop3FarmerAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTop3FarmerAddress.ForeColor = Color.Black;
            lblTop3FarmerAddress.Location = new Point(23, 24);
            lblTop3FarmerAddress.Name = "lblTop3FarmerAddress";
            lblTop3FarmerAddress.Size = new Size(165, 23);
            lblTop3FarmerAddress.TabIndex = 10;
            lblTop3FarmerAddress.Text = "Benguet Valley Farm";
            // 
            // lblTop3Farmer
            // 
            lblTop3Farmer.AutoSize = true;
            lblTop3Farmer.BackColor = Color.Transparent;
            lblTop3Farmer.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTop3Farmer.ForeColor = Color.Black;
            lblTop3Farmer.Location = new Point(23, 3);
            lblTop3Farmer.Name = "lblTop3Farmer";
            lblTop3Farmer.Size = new Size(108, 23);
            lblTop3Farmer.TabIndex = 9;
            lblTop3Farmer.Text = "Mang Kanor";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.Transparent;
            label19.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.Black;
            label19.Location = new Point(3, 11);
            label19.Name = "label19";
            label19.Size = new Size(24, 28);
            label19.TabIndex = 8;
            label19.Text = "3";
            // 
            // kryptonGroup2
            // 
            kryptonGroup2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            kryptonGroup2.Location = new Point(9, 129);
            kryptonGroup2.Margin = new Padding(3, 4, 3, 4);
            // 
            // kryptonGroup2.Panel
            // 
            kryptonGroup2.Panel.Controls.Add(lblTop2FarmerKG);
            kryptonGroup2.Panel.Controls.Add(lblTop2FarmerAddress);
            kryptonGroup2.Panel.Controls.Add(lblTop2Farmer);
            kryptonGroup2.Panel.Controls.Add(label18);
            kryptonGroup2.Panel.Padding = new Padding(2, 3, 2, 3);
            kryptonGroup2.Size = new Size(311, 61);
            kryptonGroup2.StateCommon.Back.Color1 = Color.White;
            kryptonGroup2.StateCommon.Border.Rounding = 10F;
            kryptonGroup2.TabIndex = 6;
            // 
            // lblTop2FarmerKG
            // 
            lblTop2FarmerKG.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTop2FarmerKG.AutoSize = true;
            lblTop2FarmerKG.BackColor = Color.Transparent;
            lblTop2FarmerKG.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTop2FarmerKG.ForeColor = Color.Black;
            lblTop2FarmerKG.Location = new Point(240, 13);
            lblTop2FarmerKG.Name = "lblTop2FarmerKG";
            lblTop2FarmerKG.Size = new Size(68, 23);
            lblTop2FarmerKG.TabIndex = 11;
            lblTop2FarmerKG.Text = "800 KG";
            lblTop2FarmerKG.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTop2FarmerAddress
            // 
            lblTop2FarmerAddress.AutoSize = true;
            lblTop2FarmerAddress.BackColor = Color.Transparent;
            lblTop2FarmerAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTop2FarmerAddress.ForeColor = Color.Black;
            lblTop2FarmerAddress.Location = new Point(23, 24);
            lblTop2FarmerAddress.Name = "lblTop2FarmerAddress";
            lblTop2FarmerAddress.Size = new Size(165, 23);
            lblTop2FarmerAddress.TabIndex = 10;
            lblTop2FarmerAddress.Text = "Benguet Valley Farm";
            // 
            // lblTop2Farmer
            // 
            lblTop2Farmer.AutoSize = true;
            lblTop2Farmer.BackColor = Color.Transparent;
            lblTop2Farmer.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTop2Farmer.ForeColor = Color.Black;
            lblTop2Farmer.Location = new Point(23, 3);
            lblTop2Farmer.Name = "lblTop2Farmer";
            lblTop2Farmer.Size = new Size(108, 23);
            lblTop2Farmer.TabIndex = 9;
            lblTop2Farmer.Text = "Mang Kanor";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.Transparent;
            label18.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.Black;
            label18.Location = new Point(3, 11);
            label18.Name = "label18";
            label18.Size = new Size(24, 28);
            label18.TabIndex = 8;
            label18.Text = "2";
            // 
            // kryptonGroup1
            // 
            kryptonGroup1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            kryptonGroup1.Location = new Point(9, 59);
            kryptonGroup1.Margin = new Padding(3, 4, 3, 4);
            // 
            // kryptonGroup1.Panel
            // 
            kryptonGroup1.Panel.Controls.Add(lblTop1FarmerKG);
            kryptonGroup1.Panel.Controls.Add(label17);
            kryptonGroup1.Panel.Controls.Add(lblTop1FarmerAddress);
            kryptonGroup1.Panel.Controls.Add(lblTop1Farmer);
            kryptonGroup1.Panel.Padding = new Padding(2, 3, 2, 3);
            kryptonGroup1.Size = new Size(311, 61);
            kryptonGroup1.StateCommon.Back.Color1 = Color.White;
            kryptonGroup1.StateCommon.Border.Rounding = 10F;
            kryptonGroup1.TabIndex = 5;
            // 
            // lblTop1FarmerKG
            // 
            lblTop1FarmerKG.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTop1FarmerKG.AutoSize = true;
            lblTop1FarmerKG.BackColor = Color.Transparent;
            lblTop1FarmerKG.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTop1FarmerKG.ForeColor = Color.Lime;
            lblTop1FarmerKG.Location = new Point(240, 13);
            lblTop1FarmerKG.Name = "lblTop1FarmerKG";
            lblTop1FarmerKG.Size = new Size(68, 23);
            lblTop1FarmerKG.TabIndex = 8;
            lblTop1FarmerKG.Text = "800 KG";
            lblTop1FarmerKG.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.Transparent;
            label17.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.Lime;
            label17.Location = new Point(3, 11);
            label17.Name = "label17";
            label17.Size = new Size(22, 28);
            label17.TabIndex = 7;
            label17.Text = "1";
            // 
            // lblTop1FarmerAddress
            // 
            lblTop1FarmerAddress.AutoSize = true;
            lblTop1FarmerAddress.BackColor = Color.Transparent;
            lblTop1FarmerAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTop1FarmerAddress.ForeColor = Color.Black;
            lblTop1FarmerAddress.Location = new Point(23, 24);
            lblTop1FarmerAddress.Name = "lblTop1FarmerAddress";
            lblTop1FarmerAddress.Size = new Size(165, 23);
            lblTop1FarmerAddress.TabIndex = 6;
            lblTop1FarmerAddress.Text = "Benguet Valley Farm";
            // 
            // lblTop1Farmer
            // 
            lblTop1Farmer.AutoSize = true;
            lblTop1Farmer.BackColor = Color.Transparent;
            lblTop1Farmer.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTop1Farmer.ForeColor = Color.Black;
            lblTop1Farmer.Location = new Point(23, 3);
            lblTop1Farmer.Name = "lblTop1Farmer";
            lblTop1Farmer.Size = new Size(108, 23);
            lblTop1Farmer.TabIndex = 5;
            lblTop1Farmer.Text = "Mang Kanor";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold);
            label14.ForeColor = Color.Black;
            label14.Location = new Point(6, 8);
            label14.Name = "label14";
            label14.Size = new Size(304, 35);
            label14.TabIndex = 4;
            label14.Text = "Top Farmers This Week";
            // 
            // btnNewMovement
            // 
            btnNewMovement.BackColor = Color.FromArgb(22, 101, 52);
            btnNewMovement.FlatAppearance.BorderSize = 0;
            btnNewMovement.FlatStyle = FlatStyle.Flat;
            btnNewMovement.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewMovement.ForeColor = Color.White;
            btnNewMovement.Location = new Point(999, 37);
            btnNewMovement.Margin = new Padding(3, 4, 3, 4);
            btnNewMovement.Name = "btnNewMovement";
            btnNewMovement.Size = new Size(216, 39);
            btnNewMovement.TabIndex = 5;
            btnNewMovement.Text = "New Movement";
            btnNewMovement.UseVisualStyleBackColor = false;
            // 
            // dateTimePickerDashboard
            // 
            dateTimePickerDashboard.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDashboard.Format = DateTimePickerFormat.Short;
            dateTimePickerDashboard.Location = new Point(843, 37);
            dateTimePickerDashboard.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerDashboard.Name = "dateTimePickerDashboard";
            dateTimePickerDashboard.Size = new Size(153, 34);
            dateTimePickerDashboard.TabIndex = 6;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(626, 37);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(210, 34);
            txtSearch.TabIndex = 7;
            txtSearch.Text = "Search..";
            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 238);
            Controls.Add(txtSearch);
            Controls.Add(dateTimePickerDashboard);
            Controls.Add(btnNewMovement);
            Controls.Add(pnlTopFarmers);
            Controls.Add(pnlStockPerVegetable);
            Controls.Add(pnlRecentActivity);
            Controls.Add(pnlSpoilage);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucDashboard";
            Padding = new Padding(23, 0, 23, 27);
            Size = new Size(1246, 999);
            ((System.ComponentModel.ISupportInitialize)pnlSpoilage.Panel).EndInit();
            pnlSpoilage.Panel.ResumeLayout(false);
            pnlSpoilage.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlSpoilage).EndInit();
            pnlSpoilage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlRecentActivity.Panel).EndInit();
            pnlRecentActivity.Panel.ResumeLayout(false);
            pnlRecentActivity.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlRecentActivity).EndInit();
            pnlRecentActivity.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecentStockActivity).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlStockPerVegetable.Panel).EndInit();
            pnlStockPerVegetable.Panel.ResumeLayout(false);
            pnlStockPerVegetable.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlStockPerVegetable).EndInit();
            pnlStockPerVegetable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlTopFarmers.Panel).EndInit();
            pnlTopFarmers.Panel.ResumeLayout(false);
            pnlTopFarmers.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlTopFarmers).EndInit();
            pnlTopFarmers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonGroup3.Panel).EndInit();
            kryptonGroup3.Panel.ResumeLayout(false);
            kryptonGroup3.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroup3).EndInit();
            kryptonGroup3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonGroup2.Panel).EndInit();
            kryptonGroup2.Panel.ResumeLayout(false);
            kryptonGroup2.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroup2).EndInit();
            kryptonGroup2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonGroup1.Panel).EndInit();
            kryptonGroup1.Panel.ResumeLayout(false);
            kryptonGroup1.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonGroup1).EndInit();
            kryptonGroup1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private KryptonGroup pnlSpoilage;
        private KryptonGroup pnlRecentActivity;
        private KryptonGroup pnlStockPerVegetable;
        private KryptonGroup pnlTopFarmers;
        private Label label2;
        private DataGridView dataGridViewRecentStockActivity;
        private Label lblKgLoss;
        private Label lblPriceLoss;
        private Label label4;
        private DataGridViewTextBoxColumn Item;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn Weight;
        private DataGridViewTextBoxColumn Date;
        private Button btnUrgentAction;
        private ProgressBar pbar2;
        private Label lblVegetable2;
        private ProgressBar pbar1;
        private Label lblVegetable1;
        private Label lblKgActive;
        private Label label3;
        private Label lblInventory;
        private Label lblVegetableInBay;
        private ProgressBar pbar4;
        private Label lblVegetable4;
        private ProgressBar pbar3;
        private Label lblVegetable3;
        private Label label14;
        private KryptonGroup kryptonGroup3;
        private KryptonGroup kryptonGroup2;
        private KryptonGroup kryptonGroup1;
        private Label lblTop1FarmerAddress;
        private Label lblTop1Farmer;
        private Label lblAllActive;
        private Label lblTotalDeliveries;
        private Label lblTop3FarmerKG;
        private Label lblTop3FarmerAddress;
        private Label lblTop3Farmer;
        private Label label19;
        private Label lblTop2FarmerKG;
        private Label lblTop2FarmerAddress;
        private Label lblTop2Farmer;
        private Label label18;
        private Label lblTop1FarmerKG;
        private Label label17;
        private Button btnNewMovement;
        private DateTimePicker dateTimePickerDashboard;
        private TextBox txtSearch;
    }
}
