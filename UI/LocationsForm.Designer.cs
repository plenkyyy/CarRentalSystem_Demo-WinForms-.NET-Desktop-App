namespace CarRentalSystem.Forms.Locations
{
    partial class LocationsForm
    {
        private Label lblName;
        private TextBox txtName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPhone;
        private TextBox txtPhone;
        private Button btnSave;

        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            btnSave = new Button();

            SuspendLayout();

            lblName.Text = "Name:";
            lblName.Location = new Point(12, 20);

            txtName.Location = new Point(120, 17);
            txtName.Size = new Size(250, 23);

            lblAddress.Text = "Address:";
            lblAddress.Location = new Point(12, 60);

            txtAddress.Location = new Point(120, 57);
            txtAddress.Size = new Size(250, 23);

            lblPhone.Text = "Phone:";
            lblPhone.Location = new Point(12, 100);

            txtPhone.Location = new Point(120, 97);
            txtPhone.Size = new Size(250, 23);

            btnSave.Text = "Save";
            btnSave.Location = new Point(120, 140);
            btnSave.Size = new Size(120, 35);
            btnSave.Click += btnSave_Click;

            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(btnSave);

            ClientSize = new Size(400, 200);
            Text = "Location";

            Load += LocationsForm_Load;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
