using CalorieTrackCS.Controllers;
using CalorieTrackCS.Models;
using CalorieTrackCS.Session;
using System;
using System.Drawing;
using System.Windows.Forms;
namespace CalorieTrackCS.Views
{
    public class FrmConsumo : Form
    {
        private readonly RegistroController _ctrlR = new RegistroController();
        private readonly AlimentoController _ctrlA = new AlimentoController();
        private readonly PerfilController _ctrlP = new PerfilController();
        // ── Tabla consumo del día ─────────────────────
        private DataGridView dgv = new DataGridView();
        // ── Encabezado ────────────────────────────────
        private DateTimePicker dtp = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Today
        };
        private Button btnCargar = UIConstants.BotonPrimario("Cargar");
        private TextBox txtNotas = new TextBox { Width = 260 };
        // ── Formulario de alta ────────────────────────
        private ComboBox cboAlimento = new ComboBox
        {
            Width = 200,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private TextBox txtGramos = new TextBox { Width = 80, Text = "100" };
        private ComboBox cboTiempo = new ComboBox
        {
            Width = 110,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private Label lblCalc = new Label { AutoSize = true };
        private Button btnAgregar = UIConstants.BotonPrimario("+Agregar");
        private Button btnQuitar = UIConstants.BotonPeligro("-Quitar");
        private int _idPerfil = -1;
        private int _idRegistro = -1;
        public FrmConsumo()
        {
            Text = "Consumo Diario — CalorieTrack";
            WindowState = FormWindowState.Maximized;
            BackColor = UIConstants.Fondo;
            var usr = SesionUsuario.Instancia.UsuarioActual;
            var perf = _ctrlP.PorUsuario(usr.IdUsuario);
            if (perf != null) _idPerfil = perf.IdPerfil;
            // ── DGV ───────────────────────────────────
            UIConstants.EstilizarDGV(dgv);
            dgv.Dock = DockStyle.Fill;
            dgv.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Id", Visible = false },
            new DataGridViewTextBoxColumn { Name = "Tiempo", HeaderText = "Tiempo" },
            new DataGridViewTextBoxColumn { Name = "Alimento", HeaderText = "Alimento" },
           new DataGridViewTextBoxColumn { Name = "Gramos", HeaderText = "Gramos" },
            new DataGridViewTextBoxColumn { Name = "Kcal", HeaderText = "kcal" });
            // Colorear filas por tiempo de comida
            dgv.CellFormatting += DGV_CellFormatting;
            // ── Encabezado ────────────────────────────
            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = UIConstants.VerdeClaro,
                Padding = new Padding(8, 8, 0, 0)
            };
            top.Controls.Add(new Label
            {
                Text = "Fecha:",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            dtp.Font = UIConstants.FontNormal; top.Controls.Add(dtp);
            btnCargar.Click += (s, e) => CargarDia();
            top.Controls.Add(btnCargar);
            top.Controls.Add(new Label
            {
                Text = " Notas:",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            EstCampo(txtNotas); top.Controls.Add(txtNotas);
            // ── Panel alta ────────────────────────────
            cboTiempo.Items.AddRange(new[]{
 "desayuno","almuerzo","cena","snack"});
            cboTiempo.SelectedIndex = 0;
            lblCalc.Font = UIConstants.FontNum;
            lblCalc.ForeColor = UIConstants.VerdeOscuro;
            lblCalc.Text = "kcal: --";
            var pBot = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = UIConstants.VerdeClaro,
                Padding = new Padding(8, 8, 0, 0)
            };
            pBot.Controls.Add(new Label
            {
                Text = "Alimento:",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            pBot.Controls.Add(cboAlimento);
            pBot.Controls.Add(new Label
            {
                Text = "Gramos:",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            EstCampo(txtGramos); pBot.Controls.Add(txtGramos);
            pBot.Controls.Add(new Label
            {
                Text = "Tiempo:",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            pBot.Controls.Add(cboTiempo);
            pBot.Controls.Add(lblCalc);
            pBot.Controls.Add(btnAgregar);
            pBot.Controls.Add(btnQuitar);
            var tit = new Label
            {
                Text = "Consumo del Día",
                Dock = DockStyle.Top,
                Height = 28,
                Font = UIConstants.FontHeader,
                ForeColor = UIConstants.VerdeOscuro,
                Padding = new Padding(8, 4, 0, 0)
            };
            Controls.AddRange(new Control[] { dgv, pBot, tit, top });
            var ses = SesionUsuario.Instancia;
            btnAgregar.Enabled = ses.PuedeEscribir();
            btnQuitar.Enabled = ses.PuedeEscribir();
            // Cálculo automático
            txtGramos.TextChanged += (s, e) => CalcPreview();
            cboAlimento.SelectedIndexChanged += (s, e) => CalcPreview();
            btnAgregar.Click += (s, e) => AgregarConsumo();
            btnQuitar.Click += (s, e) => QuitarConsumo();
            CargarCombos(); CargarDia();
        }
        private void EstCampo(Control c)
        {
            c.Font = UIConstants.FontNormal;
            c.BackColor = Color.White;
            c.ForeColor = UIConstants.VerdeOscuro;
        }
        private void CargarCombos()
        {
            cboAlimento.DataSource = _ctrlA.ObtenerTodos();
            cboAlimento.DisplayMember = "Nombre";
            cboAlimento.ValueMember = "IdAlimento";
        }
        /// <summary>Calcula y muestra kcal en tiempo real.</summary>
        private void CalcPreview()
        {
            if (cboAlimento.SelectedItem is not Alimento alim)
            {
                lblCalc.Text = "kcal: --"; return;
            }
            if (!decimal.TryParse(txtGramos.Text, out decimal g) || g <= 0)
            {
                lblCalc.Text = "kcal: --"; return;
            }
            decimal kcal = (g / 100m) * alim.Calorias100g;
            lblCalc.Text = $"kcal: {kcal:0.0}";
        }
        private void CargarDia()
        {
            if (_idPerfil < 0)
            {
                MessageBox.Show("Configura tu perfil primero."); return;
            }
            var reg = _ctrlR.ObtenerOCrear(_idPerfil, dtp.Value.Date);
            _idRegistro = reg.IdRegistro;
            txtNotas.Text = reg.Notas ?? string.Empty;
            RecargarTabla();
        }
        private void RecargarTabla()
        {
            dgv.Rows.Clear();
            _ctrlR.DetallesDe(_idRegistro).ForEach(d =>
            dgv.Rows.Add(
            d.IdConsumo,
           d.TiempoComida,
           d.NombreAlimento,
           $"{d.CantidadG:0.0} g",
           $"{d.CaloriasConsumidas:0.0}"));
        }
        private void AgregarConsumo()
        {
            if (cboAlimento.SelectedItem is not Alimento alim) return;
            if (!decimal.TryParse(txtGramos.Text, out decimal g) || g <= 0)
            {
                MessageBox.Show("Ingresa gramos válidos."); return;
            }
            _ctrlR.AgregarConsumo(_idRegistro, alim, g,
            cboTiempo.Text);
            RecargarTabla(); txtGramos.Text = "100";
            MessageBox.Show("Consumo registrado.", "CalorieTrack",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void QuitarConsumo()
        {
            if (dgv.CurrentRow == null || _idRegistro < 0) return;
            if (!(dgv.CurrentRow.Cells["Id"].Value is int idC)) return;
            if (MessageBox.Show("Eliminar este registro?", "Confirmar",
            MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _ctrlR.EliminarConsumo(idC, _idRegistro); RecargarTabla();
            }
        }
        /// <summary>
        /// Colorea filas según tiempo de comida:
        /// desayuno → verde #C8E6C9
        /// almuerzo → azul #BBDEFB
        /// cena → naranja#FFE0B2
        /// snack → amarillo#FFF9C4
        /// </summary>
        private void DGV_CellFormatting(object s,
        DataGridViewCellFormattingEventArgs e)
        {
            if (dgv.Rows[e.RowIndex].IsNewRow) return;
            int ti = dgv.Columns["Tiempo"]?.Index ?? -1;
            if (ti < 0) return;
            string tm = dgv.Rows[e.RowIndex].Cells[ti].Value?.ToString() ?? "snack";
            var bg = tm switch
            {
                "desayuno" => Color.FromArgb(0xC8, 0xE6, 0xC9),
                "almuerzo" => Color.FromArgb(0xBB, 0xDE, 0xFB),
                "cena" => Color.FromArgb(0xFF, 0xE0, 0xB2),
                _ => Color.FromArgb(0xFF, 0xF9, 0xC4)
            };
            e.CellStyle.BackColor = bg;
            e.CellStyle.ForeColor = UIConstants.VerdeOscuro;
        }
    }
}