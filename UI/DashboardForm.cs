using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CarRentalSystem.Services;

namespace CarRentalSystem.UI;

public partial class DashboardForm : Form
{
    private readonly DashboardService _service = new();

    public DashboardForm()
    {
        InitializeComponent();
        LoadStats();
        LoadLogo();
    }

    private void LoadStats()
    {
        try
        {
            lblCars.Text = _service.GetCarsCount().ToString();
            lblCustomers.Text = _service.GetCustomersCount().ToString();
            lblBookings.Text = _service.GetBookingsCount().ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Greška pri uèitavanju statistike: " + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadLogo()
    {
        try
        {
            var imgPath = Path.Combine(Application.StartupPath, "Assets", "Images", "logo.png");
            if (File.Exists(imgPath))
            {
                picLogo.Image = Image.FromFile(imgPath);
                picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        catch
        {
 
        }
    }
}
