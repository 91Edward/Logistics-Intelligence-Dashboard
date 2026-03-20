namespace LogisticsIntelligenceDashboard
{
    partial class MainDashboardForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvVehicles = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtRegistration = new TextBox();
            txtMake = new TextBox();
            txtModel = new TextBox();
            txtYear = new TextBox();
            txtMileage = new TextBox();
            txtStatus = new TextBox();
            btnAddVehicle = new Button();
            btnUpdateVehicle = new Button();
            btnDeleteVehicle = new Button();
            label7 = new Label();
            lblTotalDeliveries = new Label();
            lblTotalMaintenance = new Label();
            lblLowStock = new Label();
            lblTotalVehicles = new Label();
            mySqlCommand1 = new MySql.Data.MySqlClient.MySqlCommand();
            panelChart = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvVehicles).BeginInit();
            SuspendLayout();
            // 
            // dgvVehicles
            // 
            dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehicles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehicles.Dock = DockStyle.Top;
            dgvVehicles.Location = new Point(0, 0);
            dgvVehicles.Name = "dgvVehicles";
            dgvVehicles.RowHeadersWidth = 51;
            dgvVehicles.Size = new Size(1428, 301);
            dgvVehicles.TabIndex = 0;
            dgvVehicles.CellClick += dgvVehicles_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 304);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 1;
            label1.Text = "Registration";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 348);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 2;
            label2.Text = "Make";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 382);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 3;
            label3.Text = "Model";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 418);
            label4.Name = "label4";
            label4.Size = new Size(37, 20);
            label4.TabIndex = 4;
            label4.Text = "Year";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 454);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 5;
            label5.Text = "Mileage";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 484);
            label6.Name = "label6";
            label6.Size = new Size(49, 20);
            label6.TabIndex = 6;
            label6.Text = "Status";
            // 
            // txtRegistration
            // 
            txtRegistration.Location = new Point(107, 307);
            txtRegistration.Name = "txtRegistration";
            txtRegistration.Size = new Size(125, 27);
            txtRegistration.TabIndex = 7;
            // 
            // txtMake
            // 
            txtMake.Location = new Point(107, 341);
            txtMake.Name = "txtMake";
            txtMake.Size = new Size(125, 27);
            txtMake.TabIndex = 8;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(107, 375);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(125, 27);
            txtModel.TabIndex = 9;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(107, 411);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(125, 27);
            txtYear.TabIndex = 10;
            // 
            // txtMileage
            // 
            txtMileage.Location = new Point(107, 447);
            txtMileage.Name = "txtMileage";
            txtMileage.Size = new Size(125, 27);
            txtMileage.TabIndex = 11;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(107, 484);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(125, 27);
            txtStatus.TabIndex = 12;
            // 
            // btnAddVehicle
            // 
            btnAddVehicle.Location = new Point(12, 536);
            btnAddVehicle.Name = "btnAddVehicle";
            btnAddVehicle.Size = new Size(120, 29);
            btnAddVehicle.TabIndex = 13;
            btnAddVehicle.Text = "Add Vehicle";
            btnAddVehicle.UseVisualStyleBackColor = true;
            btnAddVehicle.Click += btnAddVehicle_Click;
            // 
            // btnUpdateVehicle
            // 
            btnUpdateVehicle.Location = new Point(138, 536);
            btnUpdateVehicle.Name = "btnUpdateVehicle";
            btnUpdateVehicle.Size = new Size(120, 29);
            btnUpdateVehicle.TabIndex = 14;
            btnUpdateVehicle.Text = "Update Vehicle";
            btnUpdateVehicle.UseVisualStyleBackColor = true;
            btnUpdateVehicle.Click += btnUpdateVehicle_Click;
            // 
            // btnDeleteVehicle
            // 
            btnDeleteVehicle.Location = new Point(264, 536);
            btnDeleteVehicle.Name = "btnDeleteVehicle";
            btnDeleteVehicle.Size = new Size(120, 29);
            btnDeleteVehicle.TabIndex = 15;
            btnDeleteVehicle.Text = "Delete Vehicle";
            btnDeleteVehicle.UseVisualStyleBackColor = true;
            btnDeleteVehicle.Click += btnDeleteVehicle_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(416, 339);
            label7.Name = "label7";
            label7.Size = new Size(0, 20);
            label7.TabIndex = 16;
            // 
            // lblTotalDeliveries
            // 
            lblTotalDeliveries.AutoSize = true;
            lblTotalDeliveries.Location = new Point(264, 375);
            lblTotalDeliveries.Name = "lblTotalDeliveries";
            lblTotalDeliveries.Size = new Size(111, 20);
            lblTotalDeliveries.TabIndex = 17;
            lblTotalDeliveries.Text = "Total Deliveries";
            // 
            // lblTotalMaintenance
            // 
            lblTotalMaintenance.AutoSize = true;
            lblTotalMaintenance.Location = new Point(264, 339);
            lblTotalMaintenance.Name = "lblTotalMaintenance";
            lblTotalMaintenance.Size = new Size(131, 20);
            lblTotalMaintenance.TabIndex = 18;
            lblTotalMaintenance.Text = "Total Maintenance";
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.Location = new Point(264, 414);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(76, 20);
            lblLowStock.TabIndex = 19;
            lblLowStock.Text = "Low Stock";
            // 
            // lblTotalVehicles
            // 
            lblTotalVehicles.AutoSize = true;
            lblTotalVehicles.Location = new Point(264, 310);
            lblTotalVehicles.Name = "lblTotalVehicles";
            lblTotalVehicles.Size = new Size(99, 20);
            lblTotalVehicles.TabIndex = 20;
            lblTotalVehicles.Text = "Total Vehicles";
            // 
            // mySqlCommand1
            // 
            mySqlCommand1.CacheAge = 0;
            mySqlCommand1.Connection = null;
            mySqlCommand1.EnableCaching = false;
            mySqlCommand1.Transaction = null;
            // 
            // panelChart
            // 
            panelChart.Dock = DockStyle.Right;
            panelChart.Location = new Point(564, 301);
            panelChart.MaximumSize = new Size(0, 300);
            panelChart.Name = "panelChart";
            panelChart.Size = new Size(864, 276);
            panelChart.TabIndex = 21;
            // 
            // MainDashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1428, 577);
            Controls.Add(panelChart);
            Controls.Add(lblTotalVehicles);
            Controls.Add(lblLowStock);
            Controls.Add(lblTotalMaintenance);
            Controls.Add(lblTotalDeliveries);
            Controls.Add(label7);
            Controls.Add(btnDeleteVehicle);
            Controls.Add(btnUpdateVehicle);
            Controls.Add(btnAddVehicle);
            Controls.Add(txtStatus);
            Controls.Add(txtMileage);
            Controls.Add(txtYear);
            Controls.Add(txtModel);
            Controls.Add(txtMake);
            Controls.Add(txtRegistration);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvVehicles);
            Name = "MainDashboardForm";
            Text = "Logistics Intelligence Dashboard";
            Load += MainDashboardForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVehicles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvVehicles;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtRegistration;
        private TextBox txtMake;
        private TextBox txtModel;
        private TextBox txtYear;
        private TextBox txtMileage;
        private TextBox txtStatus;
        private Button btnAddVehicle;
        private Button btnUpdateVehicle;
        private Button btnDeleteVehicle;
        private Label label7;
        private Label lblTotalDeliveries;
        private Label lblTotalMaintenance;
        private Label lblLowStock;
        private Label lblTotalVehicles;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand1;
        private Panel panelChart;
    }
}
