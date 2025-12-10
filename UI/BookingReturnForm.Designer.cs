namespace CarRentalSystem.UI.Bookings
{
    partial class BookingReturnForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DateTimePicker dtReturn;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dtReturn = new System.Windows.Forms.DateTimePicker();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.Text = "Povrat vozila";
            this.ClientSize = new System.Drawing.Size(350, 180);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;

            lblInfo.Text = "Datum i vrijeme povrata:";
            lblInfo.Location = new System.Drawing.Point(20, 30);
            lblInfo.AutoSize = true;

            dtReturn.Location = new System.Drawing.Point(20, 60);
            dtReturn.Width = 300;
            dtReturn.Value = DateTime.Now;

            btnSave.Text = "Spremi";
            btnSave.Location = new System.Drawing.Point(200, 120);
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "Odustani";
            btnCancel.Location = new System.Drawing.Point(110, 120);
            btnCancel.Click += btnCancel_Click;

            this.Controls.Add(lblInfo);
            this.Controls.Add(dtReturn);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
        }
    }
}
