using CarRentalSystem.Auth;
using RadimCarRentalSystem.UI.Controls;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.util;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class MainForm : Form
    {
        // ZA POVLAČENJE FORME
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        // AKTIVNI BUTTON
        private Button activeButton;

        public MainForm(string userName, string role)
        {
            InitializeComponent();
            InitTitlebarButtons();
            InitSidebarEffects();

            lblUser.Text = $"{userName} ({role})";

            ApplyRolePermissions(role);
        }
        var dashboard = new DashboardControl();
        dashboard.ApplyRole(CurrentUser.RoleId);

        // ======================================================================
        // ROLE PERMISSIONS
        // ======================================================================
        private void ApplyRolePermissions(string role)
        {
            if (role == "SuperAdmin")
            {
                btnEmployees.Visible = true;
                btnVehicles.Visible = true;
            }
            else if (role == "Admin")
            {
                btnEmployees.Visible = true;
                btnVehicles.Visible = false;
            }
            else
            {
                btnEmployees.Visible = false;
                btnVehicles.Visible = false;
                btnRegistrations.Visible = false;
            }
        }

        // ======================================================================
        // TITLEBAR CUSTOM
        // ======================================================================
        private PictureBox btnClose;
        private PictureBox btnMin;

        private void InitTitlebarButtons()
        {
            btnClose = new PictureBox();
            btnMin = new PictureBox();

            btnClose.Size = new Size(30, 30);
            btnMin.Size = new Size(30, 30);

            btnClose.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnMin.Anchor = AnchorStyles.Right | AnchorStyles.Top;

            btnClose.Location = new Point(topbar.Width - 35, 8);
            btnMin.Location = new Point(topbar.Width - 70, 8);

            btnClose.SizeMode = PictureBoxSizeMode.Zoom;
            btnMin.SizeMode = PictureBoxSizeMode.Zoom;

            btnClose.Image = Properties.Resources.icon_close;
            btnMin.Image = Properties.Resources.icon_minimize;

            btnClose.Cursor = Cursors.Hand;
            btnMin.Cursor = Cursors.Hand;

            btnClose.Click += (s, e) => Application.Exit();
            btnMin.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            topbar.Controls.Add(btnClose);
            topbar.Controls.Add(btnMin);

            topbar.MouseDown += Topbar_MouseDown;
        }

        // Povlačenje prozora mišem
        private void Topbar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        // ======================================================================
        // SIDEBAR HOVER & ACTIVE BUTTON
        // ======================================================================
        private void InitSidebarEffects()
        {
            foreach (Control c in sidebar.Controls)
            {
                if (c is Button btn)
                {
                    btn.MouseEnter += (s, e) =>
                    {
                        if (btn != activeButton)
                            btn.BackColor = Color.FromArgb(210, 210, 210);
                    };

                    btn.MouseLeave += (s, e) =>
                    {
                        if (btn != activeButton)
                            btn.BackColor = Color.FromArgb(230, 230, 230);
                    };

                    btn.Click += SidebarButton_Click;
                }
            }
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(230, 230, 230);
            }

            activeButton = sender as Button;
            activeButton.BackColor = Color.FromArgb(180, 210, 255); // svijetlo plava
        }

        // ======================================================================
        // NAVIGACIJA — OTVARANJE FORMI U PANELU
        // ======================================================================

        private void LoadControl(UserControl uc)
        {
            contentPanel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(uc);
        }


    }
}