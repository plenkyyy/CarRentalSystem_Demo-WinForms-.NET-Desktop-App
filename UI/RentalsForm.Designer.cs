using CarRentalSystem.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.UI
{
    partial class RentalsForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvRentals;
        private ComboBox cmbCar;
        private ComboBox cmbCustomer;
        private DateTimePicker dtStart;
        private DateTimePicker dtEnd;
        private TextBox txtTotalPrice;
        private ComboBox cmbStatus;
        private TextBox txtRentalID;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvRentals = new DataGridView();
            cmbCar = new ComboBox();
            cmbCustomer = new ComboBox();
            dtStart = new DateTimePicker();
            dtEnd = new DateTimePicker();
            txtTotalPrice = new TextBox();
            cmbStatus = new ComboBox();
            txtRentalID = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblTitle = new Label();

            SuspendLayout();

            // Title
            lblTitle.Text = "Upravljanje Najmovima";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.Location = new Point(25, 20);

            // Rentals Grid
            dgvRentals.Location = new Point(25, 80);
            dgvRentals.Size = new Size(760, 350);
            dgvRentals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRentals.ReadOnly = true;
            dgvRentals.CellClick += dgvRentals_CellClick;

            // Car combo
            cmbCar.Location = new Point(25, 460);
            cmbCar.Width = 200;

            // Customer combo
            cmbCustomer.Location = new Point(250, 460);
            cmbCustomer.Width = 200;

            // Start date
            dtStart.Location = new Point(25, 505);
            dtStart.Width = 200;

            // End date
            dtEnd.Location = new Point(250, 505);
            dtEnd.Width = 200;

            // Price
            txtTotalPrice.Location = new Point(25, 550);
            txtTotalPrice.Width = 200;
            txtTotalPrice.PlaceholderText = "Ukupna cijena";

            // Status
            cmbStatus.Location = new Point(250, 550);
            cmbStatus.Width = 200;
            cmbStatus.Items.AddRange(new[] {
                "Reserved", "Rented", "Completed", "Cancelled"
            });

            // Hidden RentalID
            txtRentalID.Visible = false;

            // Buttons
            btnAdd.Text = "Dodaj Najam";
            btnAdd.Location = new Point(500, 450);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Ažuriraj";
            btnUpdate.Location = new Point(500, 495);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Obriši";
            btnDelete.Location = new Point(500, 540);
            btnDelete.Click += btnDelete_Click;

            // Form
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(820, 620);
            Controls.Add(lblTitle);
            Controls.Add(dgvRentals);
            Controls.Add(cmbCar);
            Controls.Add(cmbCustomer);
            Controls.Add(dtStart);
            Controls.Add(dtEnd);
            Controls.Add(txtTotalPrice);
            Controls.Add(cmbStatus);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(txtRentalID);
            Load += RentalsForm_Load;

            ResumeLayout(false);
        }
    }
}
