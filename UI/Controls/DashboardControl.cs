using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace RadimCarRentalSystem.UI.Controls
{
    public partial class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
            LoadDashboard();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            btnDashboard.PerformClick();
        }
        public void ApplyRole(int roleId)
        {
            if (roleId == 3) // obični user
            {
                pnlEmployeeCount.Visible = false;
                pnlBrokenVehicles.Visible = false;
            }
        }

        private void LoadDashboard()
        {
            LoadVehicleStats();
            LoadActiveRents();
            LoadEmployeeCount();
            LoadUpcomingRegistrations();
        }

        private void LoadVehicleStats()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM vw_vehicle_stats", conn);
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblTotalVehicles.Text = reader["TotalVehicles"].ToString();
                    lblFreeVehicles.Text = reader["FreeVehicles"].ToString();
                    lblBusyVehicles.Text = reader["BusyVehicles"].ToString();
                    lblServiceVehicles.Text = reader["ServiceVehicles"].ToString();
                    lblBrokenVehicles.Text = reader["BrokenVehicles"].ToString();
                }
            }
        }

        private void LoadActiveRents()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM vw_active_rents", conn);
                var result = cmd.ExecuteScalar();
                lblActiveRents.Text = result.ToString();
            }
        }

        private void LoadEmployeeCount()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM vw_employee_count", conn);
                var result = cmd.ExecuteScalar();
                lblEmployeeCount.Text = result.ToString();
            }
        }

        private void LoadUpcomingRegistrations()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var da = new MySqlDataAdapter("SELECT * FROM vw_upcoming_registrations", conn);
                var dt = new DataTable();
                da.Fill(dt);

                dgvUpcomingRegistrations.DataSource = dt;
            }
        }
    }
}
