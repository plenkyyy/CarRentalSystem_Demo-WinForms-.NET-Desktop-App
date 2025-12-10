using System;
using System.Windows.Forms;
using CarRentalSystem.Models;
using CarRentalSystem.Services;

namespace CarRentalSystem.UI;

public partial class CustomersForm : Form
{
    private readonly CustomerService _service = new();

    public CustomersForm()
    {
        InitializeComponent();
        LoadCustomers();
    }

    private void LoadCustomers()
    {
        dgvCustomers.DataSource = _service.GetAll();
    }

    private Customer? GetSelectedCustomer()
    {
        if (dgvCustomers.CurrentRow?.DataBoundItem is Customer c)
            return c;
        return null;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var dlg = new CustomerEditForm();
        if (dlg.ShowDialog() == DialogResult.OK)
            LoadCustomers();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var c = GetSelectedCustomer();
        if (c is null) return;

        using var dlg = new CustomerEditForm(c);
        if (dlg.ShowDialog() == DialogResult.OK)
            LoadCustomers();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var c = GetSelectedCustomer();
        if (c is null) return;

        if (MessageBox.Show($"Obrisati kupca {c.FirstName} {c.LastName}?",
                "Potvrda", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            _service.Delete(c.Id);
            LoadCustomers();
        }
    }
}
