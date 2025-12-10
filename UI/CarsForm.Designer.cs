namespace CarRentalSystem.UI;

partial class CarsForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView dgvCars;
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
        dgvCars = new DataGridView();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();

        SuspendLayout();

        // dgvCars
        dgvCars.AllowUserToAddRows = false;
        dgvCars.AllowUserToDeleteRows = false;
        dgvCars.ReadOnly = true;
        dgvCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCars.MultiSelect = false;
        dgvCars.Dock = DockStyle.Top;
        dgvCars.Height = 260;
        dgvCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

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

        // CarsForm
        ClientSize = new Size(800, 320);
        Controls.AddRange(new Control[] { dgvCars, btnAdd, btnEdit, btnDelete });
        Text = "Vozila";
        StartPosition = FormStartPosition.CenterParent;

        ResumeLayout(false);
    }
}
