using System;
using System.Windows.Forms;
using LogisticsIntelligenceDashboard.Data;
using LiveCharts;
using LiveCharts.WinForms;
using System.Collections.Generic;
using System.Data;
using LiveCharts.Wpf;

namespace LogisticsIntelligenceDashboard
{
    public partial class MainDashboardForm : Form
    {
        public MainDashboardForm()
        {
            InitializeComponent();
        }

        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            DatabaseHelper dbHelper = new DatabaseHelper();

            if (dbHelper.TestConnection())
            {
                MessageBox.Show("Database connection successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvVehicles.DataSource = dbHelper.GetVehicles();
            }
            else
            {
                MessageBox.Show("Failed to connect to the database. Please check your connection settings.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            lblTotalVehicles.Text = "Total Vehicles: " + dbHelper.GetTotalVehicles();
            lblTotalDeliveries.Text = "Total Deliveries: " + dbHelper.GetTotalDeliveries();
            lblTotalMaintenance.Text = "Maintenance Cost: £" + dbHelper.GetTotalMaintenanceCost();
            lblLowStock.Text = "Low Stock Items: " + dbHelper.GetLowStockItems();

            LoadMaintenanceChart();
        }

        private void LoadMaintenanceChart()
        {
            DatabaseHelper dbHelper = new DatabaseHelper();
            DataTable dt = dbHelper.GetMaintenanceCostPerVehicle();

            var chart = new LiveCharts.WinForms.CartesianChart
            {
                Dock = DockStyle.Bottom,
                Height = 300
            };

            var values = new ChartValues<double>();
            var labels = new List<string>();

            foreach (DataRow row in dt.Rows)
            {
                values.Add(Convert.ToDouble(row["TotalCost"]));
                labels.Add(row["RegistrationNumber"].ToString());
            }

            chart.Series = new SeriesCollection
    {
        new ColumnSeries
        {
            Title = "Maintenance Cost",
            Values = values
        }
    };

            chart.AxisX.Add(new Axis
            {
                Title = "Vehicle",
                Labels = labels
            });

            chart.AxisY.Add(new Axis
            {
                Title = "Cost (£)"
            });

            panelChart.Controls.Clear();
            panelChart.Controls.Add(chart);
        }

        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            DatabaseHelper dbHelper = new DatabaseHelper();

            try
            {
                dbHelper.AddVehicle(
                    txtRegistration.Text,
                    txtMake.Text,
                    txtModel.Text,
                    int.Parse(txtYear.Text),
                    int.Parse(txtMileage.Text),
                    txtStatus.Text
                );

                MessageBox.Show("Vehicle added successfully!");

                // Refresh grid
                dgvVehicles.DataSource = dbHelper.GetVehicles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvVehicles.Rows[e.RowIndex];

                txtRegistration.Text = row.Cells["RegistrationNumber"].Value.ToString();
                txtMake.Text = row.Cells["Make"].Value.ToString();
                txtModel.Text = row.Cells["Model"].Value.ToString();
                txtYear.Text = row.Cells["Year"].Value.ToString();
                txtMileage.Text = row.Cells["Mileage"].Value.ToString();
                txtStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }

        private void btnUpdateVehicle_Click(object sender, EventArgs e)
        {
            DatabaseHelper dbHelper = new DatabaseHelper();

            int year, mileage;

            if (!int.TryParse(txtYear.Text, out year) ||
                !int.TryParse(txtMileage.Text, out mileage))
            {
                MessageBox.Show("Invalid numeric values");
                return;
            }

            int selectedId = Convert.ToInt32(dgvVehicles.CurrentRow.Cells["VehicleID"].Value);

            dbHelper.UpdateVehicle(
                selectedId,
                txtRegistration.Text,
                txtMake.Text,
                txtModel.Text,
                year,
                mileage,
                txtStatus.Text
            );

            MessageBox.Show("Vehicle updated!");

            dgvVehicles.DataSource = dbHelper.GetVehicles();
        }

        private void btnDeleteVehicle_Click(object sender, EventArgs e)
        {
            DatabaseHelper dbHelper = new DatabaseHelper();

            int selectedId = Convert.ToInt32(dgvVehicles.CurrentRow.Cells["VehicleID"].Value);

            var confirm = MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                dbHelper.DeleteVehicle(selectedId);

                MessageBox.Show("Vehicle deleted!");

                dgvVehicles.DataSource = dbHelper.GetVehicles();
            }

        }
    }
}
