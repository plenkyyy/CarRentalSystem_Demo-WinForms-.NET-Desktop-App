using System.util;

namespace CarRentalSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel sidebar;
        private Panel topbar;
        private Panel contentPanel;

        private Button btnDashboard;
        private Button btnVehicles;
        private Button btnBookings;
        private Button btnInspections;
        private Button btnRegistrations;
        private Button btnEmployees;
        private Button btnLogout;

        private PictureBox picLogo;
        private Label lblUser;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.sidebar = new Panel();
            this.topbar = new Panel();
            this.contentPanel = new Panel();

            this.btnDashboard = new Button();
            this.btnVehicles = new Button();
            this.btnBookings = new Button();
            this.btnInspections = new Button();
            this.btnRegistrations = new Button();
            this.btnEmployees = new Button();
            this.btnLogout = new Button();

            this.picLogo = new PictureBox();
            this.lblUser = new Label();

            this.SuspendLayout();

            // ========== SIDEBAR ==========
            this.sidebar.BackColor = Color.FromArgb(240, 240, 240); // light gray
            this.sidebar.Dock = DockStyle.Left;
            this.sidebar.Width = 220;
            this.sidebar.Padding = new Padding(10, 20, 10, 10);

            // LOGO
            this.picLogo.Image = Properties.Resources.company_logo;
            this.picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            this.picLogo.Dock = DockStyle.Top;
            this.picLogo.Height = 100;

            // USER LABEL
            this.lblUser.Text = "Korisnik:";
            this.lblUser.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblUser.ForeColor = Color.FromArgb(50, 50, 50);
            this.lblUser.Dock = DockStyle.Top;
            this.lblUser.Height = 40;
            this.lblUser.TextAlign = ContentAlignment.MiddleCenter;
            this.lblUser.Padding = new Padding(0, 10, 0, 10);

            // MENU BUTTON STYLE (shared)
            void Style(Button b)
            {
                b.Height = 45;
                b.Dock = DockStyle.Top;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = Color.FromArgb(230, 230, 230);
                b.ForeColor = Color.FromArgb(51, 51, 51);
                b.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(20, 0, 0, 0);
            }

            // BUTTONS
            Style(btnDashboard);
            Style(btnVehicles);
            Style(btnBookings);
            Style(btnInspections);
            Style(btnRegistrations);
            Style(btnEmployees);
            Style(btnLogout);

            btnDashboard.Text = "🏠  Dashboard";
            btnVehicles.Text = "🚗  Vozila";
            btnBookings.Text = "📅  Rezervacije";
            btnInspections.Text = "📝  Pregledi";
            btnRegistrations.Text = "📄  Registracije";
            btnEmployees.Text = "👥  Zaposlenici";
            btnLogout.Text = "🚪  Odjava";

            btnDashboard.Click += btnDashboard_Click;
            btnVehicles.Click += btnVehicles_Click;
            btnBookings.Click += btnBookings_Click;
            btnInspections.Click += btnInspections_Click;
            btnRegistrations.Click += btnRegistrations_Click;
            btnEmployees.Click += btnEmployees_Click;
            btnLogout.Click += btnLogout_Click;

            // ADD BUTTONS TO SIDEBAR
            this.sidebar.Controls.Add(btnLogout);
            this.sidebar.Controls.Add(btnEmployees);
            this.sidebar.Controls.Add(btnRegistrations);
            this.sidebar.Controls.Add(btnInspections);
            this.sidebar.Controls.Add(btnBookings);
            this.sidebar.Controls.Add(btnVehicles);
            this.sidebar.Controls.Add(btnDashboard);
            this.sidebar.Controls.Add(lblUser);
            this.sidebar.Controls.Add(picLogo);

            // ========== TOPBAR ==========
            this.topbar.BackColor = Color.FromArgb(77, 163, 255); // blue
            this.topbar.Dock = DockStyle.Top;
            this.topbar.Height = 45;

            // ========== CONTENT PANEL ==========
            this.contentPanel.Dock = DockStyle.Fill;
            this.contentPanel.BackColor = Color.White;

            // ========== MAIN FORM ==========
            this.ClientSize = new Size(1280, 720);
            this.Controls.Add(contentPanel);
            this.Controls.Add(topbar);
            this.Controls.Add(sidebar);

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1100, 650);
            this.Name = "MainForm";
            this.Text = "Rent-a-Car Sustav";

            this.ResumeLayout(false);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnVehicles_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnBookings_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnRegistrations_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnInspections_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
