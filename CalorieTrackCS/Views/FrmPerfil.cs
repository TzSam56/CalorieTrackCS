using CalorieTrackCS.Controllers;
using CalorieTrackCS.Models;
using CalorieTrackCS.Session;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CalorieTrackCS.Views
{
    public class FrmPerfil : Form
    {
        private readonly PerfilController _ctrl = new PerfilController();

        private TextBox txtPeso = new TextBox { Width = 120 };
        private TextBox txtEstatura = new TextBox { Width = 120 };
        private TextBox txtEdad = new TextBox { Width = 120 };
        private TextBox txtMeta = new TextBox { Width = 120 };

        private ComboBox cboSexo = new ComboBox
        {
            Width = 120,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        private PictureBox picFoto = new PictureBox
        {
            Width = 140,
            Height = 140,
            BorderStyle = BorderStyle.FixedSingle,
            SizeMode = PictureBoxSizeMode.Zoom
        };

        private Button btnFoto =
            UIConstants.BotonPrimario("Seleccionar Foto");

        private Button btnGuardar =
            UIConstants.BotonPrimario("Guardar Perfil");

        private Button btnCerrarSesion =
            UIConstants.BotonPeligro("Cerrar Sesión");

        private Label lblTmb = new Label
        {
            AutoSize = true,
            Font = UIConstants.FontNum,
            ForeColor = UIConstants.VerdeOscuro
        };

        private int idPerfil = 0;
        private byte[] fotoActual;

        public FrmPerfil()
        {
            Text = "Mi Perfil";
            WindowState = FormWindowState.Maximized;
            BackColor = UIConstants.Fondo;

            cboSexo.Items.AddRange(new[] { "M", "F" });

            var titulo = new Label
            {
                Text = "Perfil Nutricional",
                Dock = DockStyle.Top,
                Height = 35,
                Font = UIConstants.FontHeader,
                ForeColor = UIConstants.VerdeOscuro,
                Padding = new Padding(10, 5, 0, 0)
            };

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            panel.Controls.Add(picFoto);
            panel.Controls.Add(btnFoto);

            panel.Controls.Add(Campo("Peso (kg)", txtPeso));
            panel.Controls.Add(Campo("Estatura (cm)", txtEstatura));
            panel.Controls.Add(Campo("Edad", txtEdad));
            panel.Controls.Add(Campo("Sexo", cboSexo));
            panel.Controls.Add(Campo("Meta Calorías", txtMeta));

            panel.Controls.Add(new Label
            {
                Text = "TMB estimada",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });

            panel.Controls.Add(lblTmb);

            panel.Controls.Add(btnGuardar);
            panel.Controls.Add(btnCerrarSesion);

            Controls.Add(panel);
            Controls.Add(titulo);

            btnFoto.Click += SeleccionarFoto;
            btnGuardar.Click += (s, e) => Guardar();
            btnCerrarSesion.Click += CerrarSesion;

            txtPeso.TextChanged += (s, e) => CalcularTMB();
            txtEstatura.TextChanged += (s, e) => CalcularTMB();
            txtEdad.TextChanged += (s, e) => CalcularTMB();
            cboSexo.SelectedIndexChanged += (s, e) => CalcularTMB();

            CargarPerfil();
        }

        private Panel Campo(string texto, Control control)
        {
            var p = new Panel
            {
                Width = 400,
                Height = 40
            };

            var lbl = new Label
            {
                Text = texto,
                Width = 140,
                Font = UIConstants.FontNormal,
                Location = new Point(0, 8)
            };

            control.Location = new Point(150, 5);

            p.Controls.Add(lbl);
            p.Controls.Add(control);

            return p;
        }

        private void SeleccionarFoto(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter =
                "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                fotoActual = File.ReadAllBytes(ofd.FileName);

                using MemoryStream ms =
                    new MemoryStream(fotoActual);

                picFoto.Image = Image.FromStream(ms);
            }
        }

        private void CargarPerfil()
        {
            var usr = SesionUsuario.Instancia.UsuarioActual;

            if (usr == null)
                return;

            var p = _ctrl.PorUsuario(usr.IdUsuario);

            if (p == null)
                return;

            idPerfil = p.IdPerfil;

            txtPeso.Text = p.PesoKg.ToString();
            txtEstatura.Text = p.EstaturaCm.ToString();
            txtEdad.Text = p.Edad.ToString();
            cboSexo.Text = p.Sexo;
            txtMeta.Text = p.MetaCalorias.ToString();

            fotoActual = p.Foto;

            if (p.Foto != null)
            {
                using MemoryStream ms =
                    new MemoryStream(p.Foto);

                picFoto.Image = Image.FromStream(ms);
            }

            lblTmb.Text = $"{p.CalcularTMB():N0} kcal";
        }

        private void CalcularTMB()
        {
            if (!decimal.TryParse(txtPeso.Text, out decimal peso))
                return;

            if (!decimal.TryParse(txtEstatura.Text, out decimal est))
                return;

            if (!int.TryParse(txtEdad.Text, out int edad))
                return;

            if (string.IsNullOrWhiteSpace(cboSexo.Text))
                return;

            var p = new Perfil
            {
                PesoKg = peso,
                EstaturaCm = est,
                Edad = edad,
                Sexo = cboSexo.Text
            };

            lblTmb.Text = $"{p.CalcularTMB():N0} kcal";
        }

        private void Guardar()
        {
            try
            {
                var usr = SesionUsuario.Instancia.UsuarioActual;

                var p = new Perfil
                {
                    IdPerfil = idPerfil,
                    IdUsuario = usr.IdUsuario,
                    PesoKg = decimal.Parse(txtPeso.Text),
                    EstaturaCm = decimal.Parse(txtEstatura.Text),
                    Edad = int.Parse(txtEdad.Text),
                    Sexo = cboSexo.Text,
                    MetaCalorias = int.Parse(txtMeta.Text),
                    Foto = fotoActual
                };

                _ctrl.Guardar(p);

                MessageBox.Show(
                    "Perfil guardado correctamente.",
                    "CalorieTrack",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarPerfil();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CerrarSesion(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "¿Desea cerrar sesión?",
                "CalorieTrack",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            SesionUsuario.Instancia.Cerrar();

            Application.Restart();
        }
    }
}