using CarRentalSystem.Data;
using System;
using System.Windows.Forms;

namespace CarRentalSystem.UI.Bookings
{
    public partial class BookingReturnForm : Form
    {
        private readonly int _bookingId;
        private readonly LoggedUser _user;
        private readonly BookingRepository _repo;

        public BookingReturnForm(int bookingId, LoggedUser user)
        {
            InitializeComponent();
            _bookingId = bookingId;
            _user = user;
            _repo = new BookingRepository();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // ovdje možeš dodati unos kilometraže, oštećenja itd.
            DateTime ret = dtReturn.Value;

            _repo.SetActualReturnDate(_bookingId, ret);
            _repo.UpdateStatus(_bookingId, "COMPLETED");

            MessageBox.Show("Najam zatvoren, vozilo vraćeno.");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
