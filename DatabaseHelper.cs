using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace LogisticsIntelligenceDashboard.Data
{
    public class DatabaseHelper
    {
        private string connectionString = "server=localhost;database=logistics_dashboard_db;uid=root;pwd=root1234;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public DataTable GetMaintenanceCostPerVehicle()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                string query = @"
            SELECT v.RegistrationNumber, SUM(m.Cost) AS TotalCost
            FROM Maintenance m
            JOIN Vehicles v ON m.VehicleID = v.VehicleID
            GROUP BY v.RegistrationNumber";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public DataTable GetVehicles()
        {
            DataTable dt = new DataTable();

            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();

                    string query = "SELECT * FROM Vehicles";
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading vehicles: " + ex.Message);
            }

            return dt;
        }
        public void AddVehicle(string reg, string make, string model, int year, int mileage, string status)
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO Vehicles 
                            (RegistrationNumber, Make, Model, Year, Mileage, Status)
                            VALUES (@reg, @make, @model, @year, @mileage, @status)";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@reg", reg);
                        cmd.Parameters.AddWithValue("@make", make);
                        cmd.Parameters.AddWithValue("@model", model);
                        cmd.Parameters.AddWithValue("@year", year);
                        cmd.Parameters.AddWithValue("@mileage", mileage);
                        cmd.Parameters.AddWithValue("@status", status);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding vehicle: " + ex.Message);
            }
        }

        public void UpdateVehicle(int id, string reg, string make, string model, int year, int mileage, string status)
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();

                    string query = @"UPDATE Vehicles SET 
                            RegistrationNumber=@reg,
                            Make=@make,
                            Model=@model,
                            Year=@year,
                            Mileage=@mileage,
                            Status=@status
                            WHERE VehicleID=@id";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@reg", reg);
                        cmd.Parameters.AddWithValue("@make", make);
                        cmd.Parameters.AddWithValue("@model", model);
                        cmd.Parameters.AddWithValue("@year", year);
                        cmd.Parameters.AddWithValue("@mileage", mileage);
                        cmd.Parameters.AddWithValue("@status", status);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating vehicle: " + ex.Message);
            }
        }
        public void DeleteVehicle(int id)
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();

                    string query = "DELETE FROM Vehicles WHERE VehicleID=@id";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting vehicle: " + ex.Message);
            }
        }

        public int GetTotalDeliveries()
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Deliveries";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        

        public decimal GetTotalMaintenanceCost()
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT IFNULL(SUM(Cost),0) FROM Maintenance";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public int GetLowStockItems()
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM WarehouseStock WHERE Quantity <= ReorderLevel";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public int GetTotalVehicles()
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Vehicles";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}