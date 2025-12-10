namespace CarRentalSystem.UI.Bookings
{
    partial class BookingAddForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.ComboBox cmbCar;
        private System.Windows.Forms.ComboBox cmbPickupLocation;
        private System.Windows.Forms.ComboBox cmbDropoffLocation;
        private System.Windows.Forms.DateTimePicker dtStart;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.TextBox txtDailyRate;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label1, label2, label3, label4, label5, label6, label7, label8;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.cmbCar = new System.Windows.Forms.ComboBox();
            this.cmbPickupLocation = new System.Windows.Forms.ComboBox();
            this.cmbDropoffLocation = new System.Windows.Forms.ComboBox();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.txtDailyRate = new System.Windows.Forms.TextBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.Text = "Nova rezervacija";
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;

            int xLabel = 30, xCtrl = 180, y = 30, dy = 30;

            // labels
            label1.Text = "Klijent:"; label1.Location = new System.Drawing.Point(xLabel, y);
            label2.Text = "Vozilo:"; label2.Location = new System.Drawing.Point(xLabel, y += dy);
            label3.Text = "Pickup lokacija:"; label3.Location = new System.Drawing.Point(xLabel, y += dy);
            label4.Text = "Dropoff lokacija:"; label4.Location = new System.Drawing.Point(xLabel, y += dy);
            label5.Text = "Datum početka:"; label5.Location = new System.Drawing.Point(xLabel, y += dy);
            label6.Text = "Datum završetka:"; label6.Location = new System.Drawing.Point(xLabel, y += dy);
            label7.Text = "Dnevna cijena (€):"; label7.Location = new System.Drawing.Point(xLabel, y += dy);
            label8.Text = "Napomena:"; label8.Location = new System.Drawing.Point(xLabel, y += dy);

            // controls
            y = 30;
            cmbCustomer.Location = new System.Drawing.Point(xCtrl, y); cmbCustomer.Width = 350;
            cmbCar.Location = new System.Drawing.Point(xCtrl, y += dy); cmbCar.Width = 350;
            cmbPickupLocation.Location = new System.Drawing.Point(xCtrl, y += dy); cmbPickupLocation.Width = 350;
            cmbDropoffLocation.Location = new System.Drawing.Point(xCtrl, y += dy); cmbDropoffLocation.Width = 350;
            dtStart.Location = new System.Drawing.Point(xCtrl, y += dy); dtStart.Width = 250;
            dtEnd.Location = new System.Drawing.Point(xCtrl, y += dy); dtEnd.Width = 250;
            txtDailyRate.Location = new System.Drawing.Point(xCtrl, y += dy); txtDailyRate.Width = 100;
            txtNotes.Location = new System.Drawing.Point(xCtrl, y += dy); txtNotes.Width = 350; txtNotes.Height = 60; txtNotes.Multiline = true;

            btnSave.Text = "Spremi";
            btnSave.Location = new System.Drawing.Point(350, 340);
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "Odustani";
            btnCancel.Location = new System.Drawing.Point(230, 340);
            btnCancel.Click += btnCancel_Click;

            this.Controls.AddRange(new System.Windows.Forms.Control[]{
                label1,label2,label3,label4,label5,label6,label7,label8,
                cmbCustomer,cmbCar,cmbPickupLocation,cmbDropoffLocation,
                dtStart,dtEnd,txtDailyRate,txtNotes,btnSave,btnCancel
            });

            this.ResumeLayout(false);
        }
    }
}
