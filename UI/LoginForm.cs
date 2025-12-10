using System;
using System.Windows.Forms;
using RadimCarRentalSystem.Repositories;

public partial class LoginForm : Form
{
    private readonly UserRepository _userRepo;

    public LoginForm()
    {
        InitializeComponent();
        _userRepo = new UserRepository();
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text.Trim();

        var user = _userRepo.Login(email, password);

        if (user == null)
        {
            MessageBox.Show("Neispravan email ili lozinka!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Prijava OK → otvori MainForm i proslijedi podatke
        MainForm mf = new MainForm(user);
        mf.Show();

        this.Hide();
    }
}
