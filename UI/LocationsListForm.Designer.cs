namespace CarRentalSystem.Forms.Locations
{
    partial class LocationsListForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvLocations;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;

        private void InitializeComponent()
        {
            dgvLocations = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();

            SuspendLayout();

            dgvLocations.Location = new Point(12, 12);
            dgvLocations.Size = new Size(650, 350);
            dgvLocations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLocations.MultiSelect = false;

            btnAdd.Text = "Add";
            btnAdd.Location = new Point(12, 370);
            btnAdd.Click += btnAdd_Click;

            btnEdit.Text = "Edit";
            btnEdit.Location = new Point(100, 370);
            btnEdit.Click += btnEdit_Click;

            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(190, 370);
            btnDelete.Click += btnDelete_Click;

            Controls.Add(dgvLocations);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 420);
            Text = "Locations";

            Load += LocationsListForm_Load;

            ResumeLayout(false);
        }
    }
}
