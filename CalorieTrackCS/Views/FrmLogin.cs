using CalorieTrackCS.Controllers;
using System;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
namespace CalorieTrackCS.Views
{
    public class FrmLogin : Form
    {
        private TextBox txtUsr = new TextBox { Width = 170 };
        private TextBox txtPass = new TextBox
        {
            Width = 170,
            UseSystemPasswordChar = true
        };
        private Button btnOk = UIConstants.BotonPrimario("Entrar");
        private ProgressBar barra = new ProgressBar { Width = 200, Height = 10 };
        private Label lblMsg = new Label
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(0xFF, 0xCC, 0x80)
        };
        private Timer timer = new Timer { Interval = 30 };
        private int intentos = 0;
        private UsuarioController ctrl = new UsuarioController();

        public FrmLogin()
        {
            Text = "CalorieTrack - Login"; Size = new Size(420, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
            BackColor = UIConstants.VerdeOscuro;

            var lLogo = new Label
            {
                Text = "CalorieTrack",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = UIConstants.VerdeClaro,
                AutoSize = true,
                Location = new Point(70, 30)
            };
            var lSub = new Label
            {
                Text = "Control de Calorias y Nutrición",
                Font = UIConstants.FontSmall,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(88, 80)
            };
            var sep = new Panel
            {
                BackColor = UIConstants.VerdeAcc,
                Location = new Point(40, 108),
                Size = new Size(350, 1)
            };

            EstCampo(txtUsr); EstCampo(txtPass);
            Pos("Usuario:", txtUsr, 128, 130);
            Pos("Password:", txtPass, 168, 130);

            barra.Location = new Point(115, 210);
            barra.Style = ProgressBarStyle.Continuous;
            barra.ForeColor = UIConstants.VerdeAcc;
            barra.BackColor = UIConstants.VerdeMedio;
            btnOk.Size = new Size(150, UIConstants.BtnH);
            btnOk.Location = new Point(140, 234);
            lblMsg.Location = new Point(55, 282);

            Controls.AddRange(new Control[] { lLogo, lSub, sep, btnOk, barra, lblMsg });
            AcceptButton = btnOk;
            timer.Tick += (s, e) => {
                barra.Value = Math.Min(barra.Value + 5, 100);
                if (barra.Value >= 100) timer.Stop();
            };
            btnOk.Click += BtnOk_Click;
        }

        private void Pos(string etiq, Control c, int y, int xC)
        {
            Controls.Add(new Label
            {
                Text = etiq,
                AutoSize = true,
                Font = UIConstants.FontNormal,
                ForeColor = Color.White,
                Location = new Point(40, y + 3)
            });
            c.Location = new Point(xC, y); Controls.Add(c);
        }

        private void EstCampo(Control c)
        {
            c.BackColor = UIConstants.VerdeMedio;
            c.ForeColor = Color.White; c.Font = UIConstants.FontNormal;
        }

        private void BtnOk_Click(object s, EventArgs e)
        {
            if (intentos >= 3) { lblMsg.Text = "Bloqueado."; btnOk.Enabled = false; return; }
            barra.Value = 0; timer.Start();
            bool ok = ctrl.Login(txtUsr.Text.Trim(), txtPass.Text);
            barra.Value = 100; timer.Stop();
            if (ok) { new FrmMain().Show(); Hide(); }
            else
            {
                intentos++;
                lblMsg.Text = $"Credenciales incorrectas. {3 - intentos} intento(s).";
                txtPass.Clear();
            }
        }
    }
}