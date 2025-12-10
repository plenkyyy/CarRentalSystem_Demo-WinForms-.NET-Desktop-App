using System.Drawing;
using System.Windows.Forms;

namespace CarRentalSystem.UI
{
    public class UsersForm : Form
    {
        public UsersForm()
        {
            this.BackColor = Color.White;
            this.Text = "Zaposlenici";
            var lbl = new Label
            {
                Text = "Zaposlenici (placeholder - nadogradi logiku)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14, FontStyle.Italic)
            };
            this.Controls.Add(lbl);
        }
    }
}
