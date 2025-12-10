namespace CarRentalSystem.UI;

partial class CarEditForm
{
    private System.ComponentModel.IContainer components = null;
    private TextBox txtBrand;
    private TextBox txtModel;
    private NumericUpDown numYear;
    private ComboBox cmbFuel;
    private NumericUpDown numPrice;
    private TextBox txtImagePath;
    private CheckBox chkAvailable;
    private Button btnBrowseImage;
    private Button btnSave;
    private Button btnCancel;
    private Label lblBrand, lblModel, lblYear, lblFuel, lblPrice, lblImage, lblAvail;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        txtBrand = new TextBox();
        txtModel = new TextBox();
        numYear = new NumericUpDown();
        cmbFuel = new ComboBox();
        numPrice = new NumericUpDown();
        txtImagePath = new TextBox();
        chkAvailable = new CheckBox();
        btnBrowseImage = new Button();
        btnSave = new Button();
        btnCancel = new Button();
        lblBrand = new Label();
        lblModel = new Label();
        lblYear = new Label();
        lblFuel = new Label();
        lblPrice = new Label();
        lblImage = new Label();
        lblAvail = new Label();

        SuspendLayout();

        // labels, controls (pozicije pojednostavljene)
        lblBrand.Text = "Brand:"; lblBrand.Location = new Point(20, 20);
        txtBrand.Location = new Point(140, 16); txtBrand.Width = 220;

        lblModel.Text = "Model:"; lblModel.Location = new Point(20, 55);
        txtModel.Location = new Point(140, 51); txtModel.Width = 220;

        lblYear.Text = "Godina:"; lblYear.Location = new Point(20, 90);
        numYear.Location = new Point(140, 86);
        numYear.Minimum = 1990; numYear.Maximum = 2100; numYear.Value = 2020;

        lblFuel.Text = "Gorivo:"; lblFuel.Location = new Point(20, 125);
        cmbFuel.Location = new Point(140, 121); cmbFuel.Width = 140;
        cmbFuel.Items.AddRange(new object[] { "Petrol", "Diesel", "Hybrid", "Electric" });

        lblPrice.Text = "Cijena/dan:"; lblPrice.Location = new Point(20, 160);
        numPrice.Location = new Point(140, 156);
        numPrice.DecimalPlaces = 2; numPrice.Maximum = 10000;

        lblImage.Text = "Slika:"; lblImage.Location = new Point(20, 195);
        txtImagePath.Location = new Point(140, 191); txtImagePath.Width = 220;
        btnBrowseImage.Text = "...";
        btnBrowseImage.Location = new Point(370, 190);
        btnBrowseImage.Click += btnBrowseImage_Click;

        lblAvail.Text = "Dostupno:"; lblAvail.Location = new Point(20, 230);
        chkAvailable.Location = new Point(140, 226);
        chkAvailable.Checked = true;

        btnSave.Text = "Spremi";
        btnSave.Location = new Point(140, 270);
        btnSave.Click += btnSave_Click;

        btnCancel.Text = "Odustani";
        btnCancel.Location = new Point(240, 270);
        btnCancel.Click += btnCancel_Click;

        // form
        ClientSize = new Size(450, 320);
        Controls.AddRange(new Control[]
        {
            lblBrand, txtBrand,
            lblModel, txtModel,
            lblYear, numYear,
            lblFuel, cmbFuel,
            lblPrice, numPrice,
            lblImage, txtImagePath, btnBrowseImage,
            lblAvail, chkAvailable,
            btnSave, btnCancel
        });
        StartPosition = FormStartPosition.CenterParent;
        Text = "Vozilo";

        ResumeLayout(false);
        PerformLayout();
    }
}
