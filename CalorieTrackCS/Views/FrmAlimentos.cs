using CalorieTrackCS.Controllers;
using CalorieTrackCS.Models;
using CalorieTrackCS.Session;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalorieTrackCS.Views
{
    public class FrmAlimentos : Form
    {
        private readonly AlimentoController _ctrl = new AlimentoController();

        private DataGridView dgv = new DataGridView();

        private TextBox txtBuscar = new TextBox { Width = 220 };

        private TextBox txtNombre = new TextBox { Width = 180 };
        private TextBox txtCalorias = new TextBox { Width = 80 };
        private TextBox txtProteinas = new TextBox { Width = 80 };
        private TextBox txtCarbs = new TextBox { Width = 80 };
        private TextBox txtGrasas = new TextBox { Width = 80 };
        private TextBox txtGrupo = new TextBox { Width = 60 };

        private Button btnBuscar = UIConstants.BotonPrimario("Buscar");
        private Button btnGuardar = UIConstants.BotonPrimario("Guardar");
        private Button btnEliminar = UIConstants.BotonPeligro("Eliminar");

        private int idActual = 0;

        public FrmAlimentos()
        {
            Text = "Alimentos";
            BackColor = UIConstants.Fondo;
            WindowState = FormWindowState.Maximized;

            UIConstants.EstilizarDGV(dgv);
            dgv.Dock = DockStyle.Fill;

            dgv.Columns.Add("Id", "ID");
            dgv.Columns.Add("Grupo", "Grupo");
            dgv.Columns.Add("Nombre", "Nombre");
            dgv.Columns.Add("Calorias", "kcal/100g");
            dgv.Columns.Add("Proteinas", "Proteínas");
            dgv.Columns.Add("Carbs", "Carbohidratos");
            dgv.Columns.Add("Grasas", "Grasas");

            dgv.Columns["Id"].Visible = false;

            dgv.SelectionChanged += Dgv_SelectionChanged;

            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = UIConstants.VerdeClaro,
                Padding = new Padding(8)
            };

            top.Controls.Add(new Label
            {
                Text = "Buscar:",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });

            top.Controls.Add(txtBuscar);
            top.Controls.Add(btnBuscar);

            btnBuscar.Click += (s, e) => Buscar();

            var form = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 90,
                BackColor = UIConstants.VerdeClaro,
                Padding = new Padding(8)
            };

            form.Controls.Add(new Label { Text = "Grupo", AutoSize = true });
            form.Controls.Add(txtGrupo);

            form.Controls.Add(new Label { Text = "Nombre", AutoSize = true });
            form.Controls.Add(txtNombre);

            form.Controls.Add(new Label { Text = "Kcal", AutoSize = true });
            form.Controls.Add(txtCalorias);

            form.Controls.Add(new Label { Text = "Prot.", AutoSize = true });
            form.Controls.Add(txtProteinas);

            form.Controls.Add(new Label { Text = "Carbs", AutoSize = true });
            form.Controls.Add(txtCarbs);

            form.Controls.Add(new Label { Text = "Grasas", AutoSize = true });
            form.Controls.Add(txtGrasas);

            form.Controls.Add(btnGuardar);
            form.Controls.Add(btnEliminar);

            btnGuardar.Click += (s, e) => Guardar();
            btnEliminar.Click += (s, e) => Eliminar();

            Controls.Add(dgv);
            Controls.Add(form);
            Controls.Add(top);

            var ses = SesionUsuario.Instancia;

            btnGuardar.Enabled = ses.PuedeEscribir();
            btnEliminar.Enabled = ses.PuedeEscribir();

            CargarDatos();
        }

        private void CargarDatos()
        {
            dgv.Rows.Clear();

            foreach (var a in _ctrl.ObtenerTodos())
            {
                dgv.Rows.Add(
                    a.IdAlimento,
                    a.IdGrupo,
                    a.Nombre,
                    a.Calorias100g,
                    a.ProteinasG,
                    a.CarbohidratosG,
                    a.GrasasG);
            }
        }

        private void Buscar()
        {
            dgv.Rows.Clear();

            foreach (var a in _ctrl.Buscar(txtBuscar.Text.Trim()))
            {
                dgv.Rows.Add(
                    a.IdAlimento,
                    a.IdGrupo,
                    a.Nombre,
                    a.Calorias100g,
                    a.ProteinasG,
                    a.CarbohidratosG,
                    a.GrasasG);
            }
        }

        private void Guardar()
        {
            try
            {
                var a = new Alimento
                {
                    IdAlimento = idActual,
                    IdGrupo = int.Parse(txtGrupo.Text),
                    Nombre = txtNombre.Text,
                    Calorias100g = decimal.Parse(txtCalorias.Text),
                    ProteinasG = decimal.Parse(txtProteinas.Text),
                    CarbohidratosG = decimal.Parse(txtCarbs.Text),
                    GrasasG = decimal.Parse(txtGrasas.Text)
                };

                _ctrl.Guardar(a);

                Limpiar();
                CargarDatos();

                MessageBox.Show("Alimento guardado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Eliminar()
        {
            if (idActual == 0) return;

            if (MessageBox.Show(
                "¿Eliminar alimento?",
                "Confirmar",
                MessageBoxButtons.YesNo)
                == DialogResult.Yes)
            {
                _ctrl.Eliminar(idActual);

                Limpiar();
                CargarDatos();
            }
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;

            idActual = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);

            txtGrupo.Text = dgv.CurrentRow.Cells["Grupo"].Value?.ToString();
            txtNombre.Text = dgv.CurrentRow.Cells["Nombre"].Value?.ToString();
            txtCalorias.Text = dgv.CurrentRow.Cells["Calorias"].Value?.ToString();
            txtProteinas.Text = dgv.CurrentRow.Cells["Proteinas"].Value?.ToString();
            txtCarbs.Text = dgv.CurrentRow.Cells["Carbs"].Value?.ToString();
            txtGrasas.Text = dgv.CurrentRow.Cells["Grasas"].Value?.ToString();
        }

        private void Limpiar()
        {
            idActual = 0;

            txtGrupo.Clear();
            txtNombre.Clear();
            txtCalorias.Clear();
            txtProteinas.Clear();
            txtCarbs.Clear();
            txtGrasas.Clear();
        }
    }
}