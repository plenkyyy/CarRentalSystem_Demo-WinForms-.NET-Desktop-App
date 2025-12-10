using System.Drawing;
using System.Windows.Forms;

namespace CarRentalSystem.UI
{
    public class VehicleInspectionForm : Form
    {
        public VehicleInspectionForm()
        {
            this.BackColor = Color.White;
            this.Text = "Pregledi vozila";
            var lbl = new Label
            {
                Text = "Pregledi vozila (placeholder - nadogradi logiku)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14, FontStyle.Italic)
            };
            this.Controls.Add(lbl);
        }
    }
}
