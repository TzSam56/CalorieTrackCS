using CalorieTrackCS.Session;
using System.Drawing;
using System.Windows.Forms;
namespace CalorieTrackCS.Views
{
    public class FrmMain : Form
    {
        public FrmMain()
        {
            var ses = SesionUsuario.Instancia;
            var u = ses.UsuarioActual;
            Text = $"CalorieTrack — {u.Nombre} [{u.Rol}]";
            Size = new Size(1300, 780); StartPosition = FormStartPosition.CenterScreen;
            BackColor = UIConstants.Fondo; FormClosed += FrmMain_FormClosed;

            var top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = UIConstants.VerdeClaro
            };
            var lTit = new Label
            {
                Text = " CalorieTrack — Control Nutricional",
                Font = UIConstants.FontHeader,
                ForeColor = UIConstants.VerdeOscuro,
                AutoSize = true,
                Location = new Point(0, 12)
            };
            var lUsr = new Label
            {
                Text = $"{u.Nombre} [{u.Rol}] ",
                Font = UIConstants.FontSmall,
                ForeColor = UIConstants.VerdeOscuro,
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight
            };
            top.Controls.AddRange(new Control[] { lTit, lUsr });
            var sidebar = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = UIConstants.SidebarW,
                BackColor = UIConstants.VerdeOscuro,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(8, 12, 8, 8),
                WrapContents = false
            };
            var sLogo = new Label
            {
                Text = "CalorieTrack",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = UIConstants.VerdeClaro,
                AutoSize = false,
                Width = UIConstants.SidebarW - 16,
                Height = 36,
                TextAlign = ContentAlignment.MiddleCenter
            };
            sidebar.Controls.Add(sLogo);
            sidebar.Controls.Add(new Panel { Height = 8, Width = UIConstants.SidebarW - 16 });
            var area = new Panel { Dock = DockStyle.Fill, BackColor = UIConstants.Fondo };
            void Mod(string txt, Form f)
            {
                var b = UIConstants.BotonPrimario(txt);
                b.Width = UIConstants.SidebarW - 16; b.Margin = new Padding(0, 0, 0, 4);
                b.Click += (s, e) => {
                    area.Controls.Clear();
                    f.TopLevel = false; f.FormBorderStyle = FormBorderStyle.None;
                    f.Dock = DockStyle.Fill; area.Controls.Add(f); f.Show();
                };
                sidebar.Controls.Add(b);
            }
            Mod("Dashboard", new FrmDashboard());
            Mod("Consumo Diario", new FrmConsumo());
            Mod("Alimentos", new FrmAlimentos());
            Mod("Mi Perfil", new FrmPerfil());
            Mod("Grupos", new FrmGrupos());
            if (ses.EsOperador()) Mod("Reportes", new FrmReportes());
            if (ses.EsAdmin()) Mod("Reportes", new FrmReportes());
            if (ses.EsAdmin()) Mod("Usuarios", new FrmUsuarios());
            var primera = new FrmDashboard();

            primera.TopLevel = false;
            primera.FormBorderStyle = FormBorderStyle.None;
            primera.Dock = DockStyle.Fill;

            area.Controls.Add(primera);
            primera.Show();
            Controls.AddRange(new Control[] { area, sidebar, top });
        }
        private void FrmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (SesionUsuario.Instancia.UsuarioActual != null)
            {
                Application.Exit();
            }
        }
    }
}
