using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms;

namespace CarRentalSystem.UI
{
    public partial class RentalsForm : Form
    {
        private readonly RentalsService _rentalsService;
        private readonly CarsService _carsService;
        private readonly CustomersService _customersService;

        public RentalsForm()
        {
            InitializeComponent();
            _rentalsService = new RentalsService();
            _carsService = new CarsService();
            _customersService = new CustomersService();
        }

        private void RentalsForm_Load(object sender, EventArgs e)
        {
            LoadRentals();
            LoadCars();
            LoadCustomers();
        }

        private void LoadRentals()
        {
            dgvRentals.DataSource = _rentalsService.GetAllRentals();
        }

        private void LoadCars()
        {
            var cars = _carsService.GetAllCars();
            cmbCar.DataSource = cars;
            cmbCar.DisplayMember = "Model";
            cmbCar.ValueMember = "CarID";
        }

        private void LoadCustomers()
        {
            var customers = _customersService.GetAllCustomers();
            cmbCustomer.DataSource = customers;
            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "CustomerID";
        }

        private void dgvRentals_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtRentalID.Text = dgvRentals.Rows[e.RowIndex].Cells["RentalID"].Value.ToString();
            cmbCar.SelectedValue = dgvRentals.Rows[e.RowIndex].Cells["CarID"].Value;
            cmbCustomer.SelectedValue = dgvRentals.Rows[e.RowIndex].Cells["CustomerID"].Value;

            dtStart.Value = Convert.ToDateTime(dgvRentals.Rows[e.RowIndex].Cells["StartDate"].Value);
            dtEnd.Value = Convert.ToDateTime(dgvRentals.Rows[e.RowIndex].Cells["EndDate"].Value);

            txtTotalPrice.Text = dgvRentals.Rows[e.RowIndex].Cells["TotalPrice"].Value.ToString();
            cmbStatus.Text = dgvRentals.Rows[e.RowIndex].Cells["Status"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dtStart.Value >= dtEnd.Value)
            {
                MessageBox.Show("Krajnji datum mora biti nakon poèetnog datuma.");
                return;
            }

            // Provjera preklapanja rezervacija
            if (_rentalsService.DoesRentalOverlap(
                    (int)cmbCar.SelectedValue,
                    dtStart.Value,
                    dtEnd.Value))
            {
                MessageBox.Show("Rezervacija se preklapa s postojeæom!");
                return;
            }

            bool success = _rentalsService.AddRental(
                (int)cmbCar.SelectedValue,
                (int)cmbCustomer.SelectedValue,
                dtStart.Value,
                dtEnd.Value,
                decimal.Parse(txtTotalPrice.Text),
                cmbStatus.Text
            );

            if (success)
            {
                MessageBox.Show("Najam dodan!");
                LoadRentals();
            }
            else
            {
                MessageBox.Show("Greška pri dodavanju.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtRentalID.Text == "")
            {
                MessageBox.Show("Odaberi najam.");
                return;
            }

            if (dtStart.Value >= dtEnd.Value)
            {
                MessageBox.Show("Krajnji datum mora biti nakon poèetnog.");
                return;
            }

            bool success = _rentalsService.UpdateRental(
                int.Parse(txtRentalID.Text),
                (int)cmbCar.SelectedValue,
                (int)cmbCustomer.SelectedValue,
                dtStart.Value,
                dtEnd.Value,
                decimal.Parse(txtTotalPrice.Text),
                cmbStatus.Text
            );

            if (success)
            {
                MessageBox.Show("Uspješno ažurirano!");
                LoadRentals();
            }
            else
            {
                MessageBox.Show("Greška pri ažuriranju.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtRentalID.Text == "")
            {
                MessageBox.Show("Odaberi najam.");
                return;
            }

            if (_rentalsService.DeleteRental(int.Parse(txtRentalID.Text)))
            {
                MessageBox.Show("Najam obrisan!");
                LoadRentals();
            }
            else
            {
                MessageBox.Show("Greška pri brisanju.");
            }
        }
    }
}
