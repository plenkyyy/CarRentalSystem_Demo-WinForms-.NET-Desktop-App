using CarRentalSystem.Data;
using CarRentalSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace CarRentalSystem.UI.Bookings
{
    public partial class BookingAddForm : Form
    {
        private readonly LoggedUser _user;
        private readonly BookingRepository _repo;

        public BookingAddForm(LoggedUser user)
        {
            InitializeComponent();
            _user = user;
            _repo = new BookingRepository();

            LoadCombos();
            dtStart.Value = DateTime.Now;
            dtEnd.Value = DateTime.Now.AddDays(1);
        }

        private void LoadCombos()
        {
            using var conn = DB.GetConnection();

            // Customers
            var daCust = new MySqlDataAdapter(
                "SELECT Id, CONCAT(FirstName,' ',LastName) AS Name FROM Customers WHERE IsActive = 1", conn);
            var dtCust = new DataTable();
            daCust.Fill(dtCust);
            cmbCustomer.DataSource = dtCust;
            cmbCustomer.DisplayMember = "Name";
            cmbCustomer.ValueMember = "Id";

            // Cars (samo dostupna vozila)
            var daCar = new MySqlDataAdapter(@"
SELECT c.Id, CONCAT(c.Make,' ',c.Model,' (',c.RegistrationNumber,')') AS Name
FROM Cars c
JOIN VehicleStatus vs ON c.StatusId = vs.Id
WHERE vs.Code = 'AVAILABLE' AND c.IsActive = 1", conn);
            var dtCar = new DataTable();
            daCar.Fill(dtCar);
            cmbCar.DataSource = dtCar;
            cmbCar.DisplayMember = "Name";
            cmbCar.ValueMember = "Id";

            // Locations
            var daLoc = new MySqlDataAdapter("SELECT Id, Name FROM Locations WHERE IsActive = 1", conn);
            var dtLoc = new DataTable();
            daLoc.Fill(dtLoc);
            cmbPickupLocation.DataSource = dtLoc.Copy();
            cmbPickupLocation.DisplayMember = "Name";
            cmbPickupLocation.ValueMember = "Id";

            cmbDropoffLocation.DataSource = dtLoc;
            cmbDropoffLocation.DisplayMember = "Name";
            cmbDropoffLocation.ValueMember = "Id";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int carId = (int)cmbCar.SelectedValue;
            int custId = (int)cmbCustomer.SelectedValue;
            int pickLocId = (int)cmbPickupLocation.SelectedValue;
            int dropLocId = (int)cmbDropoffLocation.SelectedValue;

            DateTime start = dtStart.Value;
            DateTime end = dtEnd.Value;

            if (end <= start)
            {
                MessageBox.Show("Datum završetka mora biti nakon datuma početka.");
                return;
            }

            // provjera dostupnosti
            if (!_repo.IsCarAvailable(carId, start, end, null))
            {
                MessageBox.Show("Vozilo nije dostupno u zadanom periodu.");
                return;
            }

            if (!decimal.TryParse(txtDailyRate.Text, out decimal rate))
            {
                MessageBox.Show("Unesite ispravnu dnevnu cijenu.");
                return;
            }

            var b = new BookingModel
            {
                CarId = carId,
                CustomerId = custId,
                PickUpLocationId = pickLocId,
                DropOffLocationId = dropLocId,
                StartDate = start,
                EndDate = end,
                PlannedReturnDate = end,
                DailyRate = rate,
                DiscountPercent = 0,
                CreatedByUserId = _user.Id,
                Notes = txtNotes.Text
            };

            int id = _repo.Insert(b);
            if (id > 0)
            {
                MessageBox.Show("Rezervacija spremljena.");
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Dogodila se greška pri spremanju.");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
