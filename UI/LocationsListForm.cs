using CarRentalSystem.Services;
using System;
using System.Windows.Forms;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace CarRentalSystem.Forms.Locations
{
    public partial class LocationsListForm : Form
    {
        private readonly LocationService _service;

        public LocationsListForm()
        {
            InitializeComponent();
            _service = new LocationService(DbConfig.ConnectionString);
        }

        private void LocationsListForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvLocations.DataSource = _service.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var f = new LocationsForm();
            if (f.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvLocations.SelectedRows.Count == 0)
                return;

            int id = (int)dgvLocations.SelectedRows[0].Cells["Id"].Value;

            var f = new LocationsForm(id);
            if (f.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvLocations.SelectedRows.Count == 0)
                return;

            int id = (int)dgvLocations.SelectedRows[0].Cells["Id"].Value;

            if (MessageBox.Show("Delete this location?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _service.Delete(id);
                LoadData();
            }
        }
    }
}
