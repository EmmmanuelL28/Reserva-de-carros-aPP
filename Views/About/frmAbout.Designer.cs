using System.Windows.Forms;
using System.Drawing;

namespace ReservaCarrosApp.Views.NewFolder1
{
    partial class frmAbout
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle, lblBody;
        private Button btnOk;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new Label(); this.lblBody = new Label(); this.btnOk = new Button();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true; this.lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold); this.lblTitle.Location = new Point(16, 16); this.lblTitle.Text = "CarReservations";
            this.lblBody.AutoSize = true; this.lblBody.Location = new Point(18, 50); this.lblBody.Size = new Size(360, 60); this.lblBody.Text = "Demo académica\nPrimera entrega: CRUD Carros\n© 2025";
            this.btnOk.Location = new Point(290, 110); this.btnOk.Size = new Size(80, 28); this.btnOk.Text = "OK";
            this.ClientSize = new Size(384, 161); this.Controls.AddRange(new Control[] { lblTitle, lblBody, btnOk });
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.MinimizeBox = false; this.StartPosition = FormStartPosition.CenterParent; this.Text = "Acerca de";
            this.ResumeLayout(false); this.PerformLayout();
        }
    }
}