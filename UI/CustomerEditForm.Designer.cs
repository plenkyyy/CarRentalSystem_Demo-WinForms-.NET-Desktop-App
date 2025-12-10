namespace CarRentalSystem.UI;

partial class CustomerEditForm
{
    private System.ComponentModel.IContainer components = null;
    private TextBox txtFirstName;
    private TextBox txtLastName;
    private TextBox txtEmail;
    private TextBox txtPhone;
    private TextBox txtLicense;
    private Button btnSave;
    private Button btnCancel;
    private Label lblFirst, lblLast, lblEmail, lblPhone, lblLicense;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        txtFirstName = new TextBox();
        txtLastName = new TextBox();
        txtEmail = new TextBox();
        txtPhone = new TextBox();
        txtLicense = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        lblFirst = new Label();
        lblLast = new Label();
        lblEmail = new Label();
        lblPhone = new Label();
        lblLicense = new Label();

        SuspendLayout();

        int xLabel = 20, xEdit = 140, y = 20, step = 35, width = 220;

        lblFirst.Text = "Ime:"; lblFirst.Location = new Point(xLabel, y);
        txtFirstName.Location = new Point(xEdit, y - 4); txtFirstName.Width = width;

        y += step;
        lblLast.Text = "Prezime:"; lblLast.Location = new Point(xLabel, y);
        txtLastName.Location = new Point(xEdit, y - 4); txtLastName.Width = width;

        y += step;
        lblEmail.Text = "Email:"; lblEmail.Location = new Point(xLabel, y);
        txtEmail.Location = new Point(xEdit, y - 4); txtEmail.Width = width;

        y += step;
        lblPhone.Text = "Telefon:"; lblPhone.Location = new Point(xLabel, y);
        txtPhone.Location = new Point(xEdit, y - 4); txtPhone.Width = width;

        y += step;
        lblLicense.Text = "Broj vozačke:"; lblLicense.Location = new Point(xLabel, y);
        txtLicense.Location = new Point(xEdit, y - 4); txtLicense.Width = width;

        btnSave.Text = "Spremi";
        btnSave.Location = new Point(xEdit, y + 40);
        btnSave.Click += btnSave_Click;

        btnCancel.Text = "Odustani";
        btnCancel.Location = new Point(xEdit + 100, y + 40);
        btnCancel.Click += btnCancel_Click;

        ClientSize = new Size(420, y + 90);
        Controls.AddRange(new Control[]
        {
            lblFirst, txtFirstName,
            lblLast, txtLastName,
            lblEmail, txtEmail,
            lblPhone, txtPhone,
            lblLicense, txtLicense,
            btnSave, btnCancel
        });
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kupac";

        ResumeLayout(false);
        PerformLayout();
    }
}
