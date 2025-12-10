using CarRentalSystem.Data.Models;
using CarRentalSystem.Services;
using System;
using System.Windows.Forms;
using System.Xml.Linq;
using static Google.Protobuf.Reflection.SourceCodeInfo.Types;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace CarRentalSystem.Forms.Locations
{
    public partial class LocationsForm : Form
    {
        private readonly LocationService _service;
        private readonly int _id;
        private Location _loc;

        public LocationsForm(int id = 0)
        {
            InitializeComponent();
            _service = new LocationService(DbConfig.ConnectionString);
            _id = id;
        }

        private void LocationsForm_Load(object sender, EventArgs e)
        {
            if (_id > 0)
            {
                _loc = _service.Get(_id);
                txtName.Text = _loc.Name;
                txtAddress.Text = _loc.Address;
                txtPhone.Text = _loc.Phone;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_loc == null)
                _loc = new Location();

            _loc.Name = txtName.Text.Trim();
            _loc.Address = txtAddress.Text.Trim();
            _loc.Phone = txtPhone.Text.Trim();

            _service.Save(_loc);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
