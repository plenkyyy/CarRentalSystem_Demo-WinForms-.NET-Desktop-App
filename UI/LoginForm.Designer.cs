using System.util;

namespace CarRentalSystem
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTop;
        private Label lblTitle;
        private PictureBox btnCloseSmall;

        private PictureBox picLogo;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Label lblSubtitle;

        public object Controls { get; private set; }
        public Size ClientSize { get; private set; }

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new Panel();
            this.lblTitle = new Label();
            this.btnCloseSmall = new PictureBox();

            this.picLogo = new PictureBox();
            this.txtLogin = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnExit = new Button();
            this.lblSubtitle = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCloseSmall)).BeginInit();
            this.SuspendLayout();

            // panelTop
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 40;
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(77, 163, 255);
            this.panelTop.MouseDown += panelTop_MouseDown;

            // lblTitle
            this.lblTitle.Text = "Rent-a-Car sustav";
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(15, 10);

            // btnCloseSmall
            this.btnCloseSmall.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCloseSmall.Size = new Size(20, 20);
            this.btnCloseSmall.Location = new Point(360, 10);
            this.btnCloseSmall.SizeMode = PictureBoxSizeMode.Zoom;
            this.btnCloseSmall.Image = Properties.Resources.icon_close;
            this.btnCloseSmall.Cursor = Cursors.Hand;
            this.btnCloseSmall.Click += (s, e) => Application.Exit();

            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.btnCloseSmall);

            // picLogo
            this.picLogo.Image = Properties.Resources.company_logo;
            this.picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            this.picLogo.Location = new Point(120, 60);
            this.picLogo.Size = new Size(160, 120);

            // lblSubtitle
            this.lblSubtitle.Text = "Prijava u sustav";
            this.lblSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            this.lblSubtitle.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblSubtitle.AutoSize = true;

            // txtLogin
            this.txtLogin.Location = new Point(70, 230);
            this.txtLogin.Size = new Size(260, 30);
            this.txtLogin.Font = new Font("Segoe UI", 11F);
            this.txtLogin.PlaceholderText = "Korisničko ime ili email";

            // txtPassword
            this.txtPassword.Location = new Point(70, 275);
            this.txtPassword.Size = new Size(260, 30);
            this.txtPassword.Font = new Font("Segoe UI", 11F);
            this.txtPassword.PlaceholderText = "Lozinka";
            this.txtPassword.PasswordChar = '●';

            // btnLogin
            this.btnLogin.Text = "Prijava";
            this.btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnLogin.BackColor = Color.FromArgb(77, 163, 255);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Location = new Point(70, 325);
            this.btnLogin.Size = new Size(260, 40);
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += btnLogin_Click;

            // btnExit
            this.btnExit.Text = "Izlaz";
            this.btnExit.Font = new Font("Segoe UI", 10F);
            this.btnExit.BackColor = Color.FromArgb(230, 230, 230);
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.Location = new Point(70, 375);
            this.btnExit.Size = new Size(260, 32);
            this.btnExit.Cursor = Cursors.Hand;
            this.btnExit.Click += btnExit_Click;

            // LoginForm
            this.ClientSize = new Size(400, 440);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnExit);

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Name = "LoginForm";

            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCloseSmall)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
