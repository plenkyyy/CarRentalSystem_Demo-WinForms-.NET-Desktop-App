using System;
using System.Windows.Forms;
using CarRentalSystem.Models;
using CarRentalSystem.Services;

namespace CarRentalSystem.UI;

public partial class CustomerEditForm : Form
{
    private readonly CustomerService _service = new();
    private readonly Customer _customer;
    private readonly bool _isNew;

    public CustomerEditForm()
    {
        InitializeComponent();
        _customer = new Customer();
        _isNew = true;
    }

    public CustomerEditForm(Customer customer) : this()
    {
        _customer = customer;
        _isNew = false;

        txtFirstName.Text = customer.FirstName;
        txtLastName.Text = customer.LastName;
        txtEmail.Text = customer.Email;
        txtPhone.Text = customer.Phone;
        txtLicense.Text = customer.LicenseNumber;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            _customer.FirstName = txtFirstName.Text.Trim();
            _customer.LastName = txtLastName.Text.Trim();
            _customer.Email = txtEmail.Text.Trim();
            _customer.Phone = txtPhone.Text.Trim();
            _customer.LicenseNumber = txtLicense.Text.Trim();

            if (_isNew)
                _service.Create(_customer);
            else
                _service.Update(_customer);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Greška pri spremanju kupca: " + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
