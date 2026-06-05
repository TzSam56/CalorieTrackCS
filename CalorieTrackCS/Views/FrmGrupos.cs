using CalorieTrackCS.Controllers;
using CalorieTrackCS.Models;
using CalorieTrackCS.Session;
using System;
using System.Windows.Forms;

namespace CalorieTrackCS.Views
{
    public class FrmGrupos : Form
    {
        private readonly GrupoAlimenticioController _ctrl =
            new GrupoAlimenticioController();

        private DataGridView dgv = new DataGridView();

        private TextBox txtNombre = new TextBox { Width = 200 };
        private TextBox txtDescripcion = new TextBox
        {
            Width = 300
        };

        private Button btnGuardar =
            UIConstants.BotonPrimario("Guardar");

        private Button btnEliminar =
            UIConstants.BotonPeligro("Eliminar");

        private int idActual = 0;

        public FrmGrupos()
        {
            Text = "Grupos Alimenticios";
            BackColor = UIConstants.Fondo;
            WindowState = FormWindowState.Maximized;

            UIConstants.EstilizarDGV(dgv);
            dgv.Dock = DockStyle.Fill;

            dgv.Columns.Add("Id", "ID");
            dgv.Columns.Add("Nombre", "Nombre");
            dgv.Columns.Add("Descripcion", "Descripción");

            dgv.Columns["Id"].Visible = false;

            dgv.SelectionChanged += Dgv_SelectionChanged;

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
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
                Text = "Descripción",
                AutoSize = true
            });

            panel.Controls.Add(txtDescripcion);

            panel.Controls.Add(btnGuardar);
            panel.Controls.Add(btnEliminar);

            btnGuardar.Click += (s, e) => Guardar();
            btnEliminar.Click += (s, e) => Eliminar();

            Controls.Add(dgv);
            Controls.Add(panel);

            var ses = SesionUsuario.Instancia;

            btnGuardar.Enabled = ses.PuedeEscribir();
            btnEliminar.Enabled = ses.PuedeEscribir();

            CargarDatos();
        }

        private void CargarDatos()
        {
            dgv.Rows.Clear();

            foreach (var g in _ctrl.ObtenerTodos())
            {
                dgv.Rows.Add(
                    g.IdGrupo,
                    g.Nombre,
                    g.Descripcion);
            }
        }

        private void Guardar()
        {
            try
            {
                var g = new GrupoAlimenticio
                {
                    IdGrupo = idActual,
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim()
                };

                _ctrl.Guardar(g);

                Limpiar();
                CargarDatos();

                MessageBox.Show("Grupo guardado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Eliminar()
        {
            if (idActual == 0)
                return;

            if (MessageBox.Show(
                "¿Eliminar grupo?",
                "Confirmar",
                MessageBoxButtons.YesNo)
                == DialogResult.Yes)
            {
                _ctrl.Eliminar(idActual);

                Limpiar();
                CargarDatos();
            }
        }

        private void Dgv_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (dgv.CurrentRow == null)
                return;

            idActual = Convert.ToInt32(
                dgv.CurrentRow.Cells["Id"].Value);

            txtNombre.Text =
                dgv.CurrentRow.Cells["Nombre"].Value?.ToString();

            txtDescripcion.Text =
                dgv.CurrentRow.Cells["Descripcion"].Value?.ToString();
        }

        private void Limpiar()
        {
            idActual = 0;

            txtNombre.Clear();
            txtDescripcion.Clear();
        }
    }
}