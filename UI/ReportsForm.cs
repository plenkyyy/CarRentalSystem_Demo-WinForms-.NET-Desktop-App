using System.Drawing;
using System.Windows.Forms;

namespace CarRentalSystem.UI
{
    public class ReportsForm : Form
    {
        public ReportsForm()
        {
            this.BackColor = Color.White;
            this.Text = "Izvještaji";
            var lbl = new Label
            {
                Text = "Izvještaji (placeholder - nadogradi logiku)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14, FontStyle.Italic)
            };
            this.Controls.Add(lbl);
        }
    }
}
