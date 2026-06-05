using CalorieTrackCS.Controllers;
using CalorieTrackCS.Models;
using System;
using System.Windows.Forms;

namespace CalorieTrackCS.Views
{
    public class FrmUsuarios : Form
    {
        private readonly UsuarioController _ctrl =
            new UsuarioController();

        private DataGridView dgv = new DataGridView();

        private TextBox txtNombre = new TextBox { Width = 180 };
        private TextBox txtUsuario = new TextBox { Width = 150 };
        private TextBox txtPass = new TextBox
        {
            Width = 150,
            UseSystemPasswordChar = true
        };

        private ComboBox cboRol = new ComboBox
        {
            Width = 120,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        private Button btnNuevo =
            UIConstants.BotonPrimario("Crear Usuario");

        private Button btnEstado =
            UIConstants.BotonPeligro("Activar/Desactivar");

        public FrmUsuarios()
        {
            Text = "Administración de Usuarios";
            WindowState = FormWindowState.Maximized;
            BackColor = UIConstants.Fondo;

            UIConstants.EstilizarDGV(dgv);

            dgv.Dock = DockStyle.Fill;

            dgv.Columns.Add("Id", "ID");
            dgv.Columns.Add("Nombre", "Nombre");
            dgv.Columns.Add("Usuario", "Usuario");
            dgv.Columns.Add("Rol", "Rol");
            dgv.Columns.Add("Activo", "Activo");

            dgv.Columns["Id"].Visible = false;

            cboRol.Items.AddRange(new[]
            {
                "admin",
                "operador",
                "consultor"
            });

            cboRol.SelectedIndex = 1;

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 75,
                BackColor = UIConstants.VerdeClaro,
                Padding = new Padding(10)
            };

            panel.Controls.Add(new Label
            {
                Text = "Nombre",
                AutoSize = true
            });

            panel.Controls.Add(txtNombre);

            panel.Controls.Add(new Label
            {
                Text = "Usuario",
                AutoSize = true
            });

            panel.Controls.Add(txtUsuario);

            panel.Controls.Add(new Label
            {
                Text = "Contraseña",
                AutoSize = true
            });

            panel.Controls.Add(txtPass);

            panel.Controls.Add(new Label
            {
                Text = "Rol",
                AutoSize = true
            });

            panel.Controls.Add(cboRol);

            panel.Controls.Add(btnNuevo);
            panel.Controls.Add(btnEstado);

            btnNuevo.Click += (s, e) => CrearUsuario();
            btnEstado.Click += (s, e) => CambiarEstado();

            Controls.Add(dgv);
            Controls.Add(panel);

            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            dgv.Rows.Clear();

            foreach (var u in _ctrl.ObtenerTodos())
            {
                dgv.Rows.Add(
                    u.IdUsuario,
                    u.Nombre,
                    u.UserName,
                    u.Rol,
                    u.Activo ? "Sí" : "No");
            }
        }

        private void CrearUsuario()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Nombre requerido.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    MessageBox.Show("Usuario requerido.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    MessageBox.Show("Contraseña requerida.");
                    return;
                }

                var u = new Usuario
                {
                    Nombre = txtNombre.Text.Trim(),
                    UserName = txtUsuario.Text.Trim(),
                    Rol = cboRol.Text,
                    Activo = true
                };

                _ctrl.Registrar(u, txtPass.Text);

                txtNombre.Clear();
                txtUsuario.Clear();
                txtPass.Clear();

                CargarUsuarios();

                MessageBox.Show(
                    "Usuario registrado correctamente.",
                    "CalorieTrack",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CambiarEstado()
        {
            if (dgv.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dgv.CurrentRow.Cells["Id"].Value);

            bool activo =
                dgv.CurrentRow.Cells["Activo"].Value
                .ToString() == "Sí";

            _ctrl.CambiarEstado(id, !activo);

            CargarUsuarios();
        }
    }
}