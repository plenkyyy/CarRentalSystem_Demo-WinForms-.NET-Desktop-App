namespace CarRentalSystem.UI;

partial class DashboardForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblCarsTitle;
    private Label lblCustomersTitle;
    private Label lblBookingsTitle;
    private Label lblCars;
    private Label lblCustomers;
    private Label lblBookings;
    private PictureBox picLogo;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblCarsTitle = new Label();
        lblCustomersTitle = new Label();
        lblBookingsTitle = new Label();
        lblCars = new Label();
        lblCustomers = new Label();
        lblBookings = new Label();
        picLogo = new PictureBox();

        SuspendLayout();

        // zajednički stil
        Font bigFont = new Font("Segoe UI", 18, FontStyle.Bold);
        Font smallFont = new Font("Segoe UI", 10, FontStyle.Regular);

        // lblCarsTitle
        lblCarsTitle.Text = "Ukupno vozila";
        lblCarsTitle.Font = smallFont;
        lblCarsTitle.Location = new Point(40, 40);
        lblCarsTitle.AutoSize = true;

        // lblCars
        lblCars.Text = "0";
        lblCars.Font = bigFont;
        lblCars.Location = new Point(40, 70);
        lblCars.AutoSize = true;

        // lblCustomersTitle
        lblCustomersTitle.Text = "Ukupno kupaca";
        lblCustomersTitle.Font = smallFont;
        lblCustomersTitle.Location = new Point(260, 40);
        lblCustomersTitle.AutoSize = true;

        // lblCustomers
        lblCustomers.Text = "0";
        lblCustomers.Font = bigFont;
        lblCustomers.Location = new Point(260, 70);
        lblCustomers.AutoSize = true;

        // lblBookingsTitle
        lblBookingsTitle.Text = "Ukupno rezervacija";
        lblBookingsTitle.Font = smallFont;
        lblBookingsTitle.Location = new Point(480, 40);
        lblBookingsTitle.AutoSize = true;

        // lblBookings
        lblBookings.Text = "0";
        lblBookings.Font = bigFont;
        lblBookings.Location = new Point(480, 70);
        lblBookings.AutoSize = true;

        // picLogo
        picLogo.Location = new Point(40, 150);
        picLogo.Size = new Size(200, 80);
        picLogo.BorderStyle = BorderStyle.None;

        // DashboardForm
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 300);
        Controls.AddRange(new Control[]
        {
            lblCarsTitle, lblCars,
            lblCustomersTitle, lblCustomers,
            lblBookingsTitle, lblBookings,
            picLogo
        });
        Text = "Dashboard";
        StartPosition = FormStartPosition.CenterParent;

        ResumeLayout(false);
        PerformLayout();
    }
}
