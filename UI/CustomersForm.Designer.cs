namespace CarRentalSystem.UI;

partial class CustomersForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView dgvCustomers;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        dgvCustomers = new DataGridView();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();

        SuspendLayout();

        // dgvCustomers
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.ReadOnly = true;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.MultiSelect = false;
        dgvCustomers.Dock = DockStyle.Top;
        dgvCustomers.Height = 260;
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // btnAdd
        btnAdd.Text = "Dodaj";
        btnAdd.Location = new Point(20, 270);
        btnAdd.Click += btnAdd_Click;

        // btnEdit
        btnEdit.Text = "Uredi";
        btnEdit.Location = new Point(110, 270);
        btnEdit.Click += btnEdit_Click;

        // btnDelete
        btnDelete.Text = "Obriši";
        btnDelete.Location = new Point(200, 270);
        btnDelete.Click += btnDelete_Click;

        // CustomersForm
        ClientSize = new Size(800, 320);
        Controls.AddRange(new Control[] { dgvCustomers, btnAdd, btnEdit, btnDelete });
        Text = "Kupci";
        StartPosition = FormStartPosition.CenterParent;

        ResumeLayout(false);
    }
}
