using System;
using System.Windows.Forms;
using CarRentalSystem.Models;
using CarRentalSystem.Services;

namespace CarRentalSystem.UI;

public partial class CarsForm : Form
{
    private readonly CarService _service = new();

    public CarsForm()
    {
        InitializeComponent();
        LoadCars();
    }

    private void LoadCars()
    {
        var cars = _service.GetAllCars();
        dgvCars.DataSource = cars;
    }

    private Car? GetSelectedCar()
    {
        if (dgvCars.CurrentRow?.DataBoundItem is Car car)
            return car;
        return null;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var dlg = new CarEditForm();
        if (dlg.ShowDialog() == DialogResult.OK)
            LoadCars();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var car = GetSelectedCar();
        if (car is null) return;

        using var dlg = new CarEditForm(car);
        if (dlg.ShowDialog() == DialogResult.OK)
            LoadCars();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var car = GetSelectedCar();
        if (car is null) return;

        if (MessageBox.Show($"Obrisati vozilo {car.Brand} {car.Model}?",
                "Potvrda", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            _service.DeleteCar(car.Id);
            LoadCars();
        }
    }
}
