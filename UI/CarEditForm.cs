using System;
using System.Windows.Forms;
using CarRentalSystem.Models;
using CarRentalSystem.Services;

namespace CarRentalSystem.UI;

public partial class CarEditForm : Form
{
    private readonly CarService _service = new();
    private readonly Car _car;
    private readonly bool _isNew;

    public CarEditForm()
    {
        InitializeComponent();
        _car = new Car { Available = true };
        _isNew = true;
    }

    public CarEditForm(Car car) : this()
    {
        _car = car;
        _isNew = false;

        txtBrand.Text = car.Brand;
        txtModel.Text = car.Model;
        numYear.Value = car.Year;
        cmbFuel.Text = car.Fuel;
        numPrice.Value = car.PricePerDay;
        txtImagePath.Text = car.ImagePath;
        chkAvailable.Checked = car.Available;
    }

    private void btnBrowseImage_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp",
            InitialDirectory = Application.StartupPath + "\\Assets\\Images"
        };

        if (ofd.ShowDialog() == DialogResult.OK)
            txtImagePath.Text = ofd.FileName;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            _car.Brand = txtBrand.Text.Trim();
            _car.Model = txtModel.Text.Trim();
            _car.Year = (int)numYear.Value;
            _car.Fuel = cmbFuel.Text;
            _car.PricePerDay = numPrice.Value;
            _car.ImagePath = txtImagePath.Text.Trim();
            _car.Available = chkAvailable.Checked;

            if (_isNew)
                _service.CreateCar(_car);
            else
                _service.UpdateCar(_car);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Greška pri spremanju vozila: " + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
