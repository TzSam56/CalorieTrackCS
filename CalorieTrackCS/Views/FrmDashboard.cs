using CalorieTrackCS.Controllers;
using CalorieTrackCS.Session;
using System;
using System.Drawing;
using System.Windows.Forms;
namespace CalorieTrackCS.Views
{
    // Diseño prototipo E6:
    // ┌───────────────────────────────────────────────────────┐
    // │ Bienvenido, [Nombre] Fecha:[DatePicker] [Cargar] │
    // ├───────────────────────────────────────────────────────┤
    // │ ┌────────────┐ ┌────────────┐ ┌─────────────────┐ │
    // │ │ META │ │ CONSUMIDO │ │ RESTANTE │ │
    // │ │ 2000 kcal │ │ 850 kcal │ │ 1150 kcal │ │
    // │ │ (verde) │ │ (azul) │ │ (naranja) │ │
    // │ └────────────┘ └────────────┘ └─────────────────┘ │
    // ├─── ProgressBar [████████░░░░] 42% ───────────────────┤
    // │ Historial (últimos 7 días) — DataGridView │
    // └───────────────────────────────────────────────────────┘
    public class FrmDashboard : Form
    {
        private readonly RegistroController _ctrlR = new RegistroController();
        private readonly PerfilController _ctrlP = new PerfilController();
        // ── Tarjetas ──────────────────────────────────
        private Label lblMeta = new Label();
        private Label lblConsumido = new Label();
        private Label lblRestante = new Label();
        private Panel tarjMeta, tarjConsu, tarjRest;
        // ── Barra progreso ────────────────────────────
        private ProgressBar barProg = new ProgressBar
        {
            Width = 560,
            Height = 22,
            Style = ProgressBarStyle.Continuous
        };
        private Label lblPct = new Label { AutoSize = true };
        // ── Historial ─────────────────────────────────
        private DataGridView dgvHist = new DataGridView();
        // ── Selector de fecha ─────────────────────────
        private DateTimePicker dtp = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Today
        };
        private Button btnCargar = UIConstants.BotonPrimario("Ver día");
        private int _idPerfil = -1;
        private int _metaCal = 2000;
        public FrmDashboard()
        {
            Text = "Dashboard — CalorieTrack";
            WindowState = FormWindowState.Maximized;
            BackColor = UIConstants.Fondo;
            var usr = SesionUsuario.Instancia.UsuarioActual;
            var perf = _ctrlP.PorUsuario(usr.IdUsuario);
            if (perf != null) { _idPerfil = perf.IdPerfil; _metaCal = perf.MetaCalorias; }
            // ── Encabezado ────────────────────────────
            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = UIConstants.VerdeClaro,
                Padding = new Padding(8, 8, 0, 0)
            };
            var lBienV = new Label
            {
                Text = $"Bienvenido, {usr.Nombre}",
                Font = UIConstants.FontHeader,
                ForeColor = UIConstants.VerdeOscuro,
                AutoSize = true
            };
            top.Controls.Add(lBienV);
            top.Controls.Add(new Panel { Width = 30, Height = 1 });
            top.Controls.Add(new Label
            {
                Text = "Fecha:",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            dtp.Font = UIConstants.FontNormal; top.Controls.Add(dtp);
            btnCargar.Click += (s, e) => ActualizarDia();
            top.Controls.Add(btnCargar);
            // ── Tarjetas de métricas ──────────────────
            tarjMeta = UIConstants.TarjetaMetrica(
            "META DIARIA (kcal)", ref lblMeta, UIConstants.VerdeMedio);
            tarjConsu = UIConstants.TarjetaMetrica(
            "CONSUMIDO (kcal)", ref lblConsumido, UIConstants.Azul);
            tarjRest = UIConstants.TarjetaMetrica(
            "RESTANTE (kcal)", ref lblRestante, UIConstants.Naranja);
            var panTarj = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = UIConstants.Fondo,
                Padding = new Padding(20, 8, 0, 0)
            };
            panTarj.Controls.AddRange(new Control[] { tarjMeta, tarjConsu, tarjRest });
            // ── Barra progreso ────────────────────────
            barProg.ForeColor = UIConstants.VerdeAcc;
            barProg.BackColor = Color.FromArgb(0xE0, 0xF2, 0xE1);
            lblPct.Font = UIConstants.FontNum;
            lblPct.ForeColor = UIConstants.VerdeMedio;
            var panProg = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = UIConstants.Fondo,
                Padding = new Padding(20, 6, 0, 0)
            };
            panProg.Controls.Add(new Label
            {
                Text = "Progreso: ",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            panProg.Controls.Add(barProg);
            panProg.Controls.Add(lblPct);
            // ── Historial ─────────────────────────────
            UIConstants.EstilizarDGV(dgvHist);
            dgvHist.Dock = DockStyle.Fill;
            dgvHist.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Fecha", Name = "fecha" },
            new DataGridViewTextBoxColumn { HeaderText = "Consumido", Name = "cons" },
            new DataGridViewTextBoxColumn { HeaderText = "Meta", Name = "meta" },
            new DataGridViewTextBoxColumn { HeaderText = "% Completado", Name = "pct" });
            var panHist = new Panel { Dock = DockStyle.Fill };
            var titHist = new Label
            {
                Text = "Historial reciente (últimos 7 días)",
                Dock = DockStyle.Top,
                Height = 28,
                Font = UIConstants.FontHeader,
                ForeColor = UIConstants.VerdeOscuro,
                Padding = new Padding(8, 4, 0, 0)
            };
            panHist.Controls.AddRange(new Control[] { dgvHist, titHist });
            Controls.AddRange(new Control[] { panHist, panProg, panTarj, top });
            ActualizarDia();
        }
        private void ActualizarDia()
        {
            if (_idPerfil < 0) { lblMeta.Text = "Sin perfil"; return; }
            try
            {
                var reg = _ctrlR.ObtenerOCrear(_idPerfil, dtp.Value.Date);
                decimal consumido = reg.TotalCalorias;
                decimal restante = _metaCal - consumido;
                int pct = (int)Math.Min(100m, (consumido / _metaCal) * 100m);
                lblMeta.Text = $"{_metaCal:N0}";
                lblConsumido.Text = $"{consumido:N0}";
                lblRestante.Text = restante >= 0
                ? $"{restante:N0}"
               : $"Exceso: {-restante:N0}";
                // Color dinámico del restante
                tarjRest.BackColor = restante < 0
                ? UIConstants.RojoPeligro : UIConstants.Naranja;
                barProg.Value = pct;
                lblPct.Text = $"{pct}%";
                barProg.ForeColor = pct >= 100 ? UIConstants.RojoPeligro :
                pct >= 70 ? UIConstants.Naranja :
                UIConstants.VerdeAcc;
                // Historial 7 días
                dgvHist.Rows.Clear();
                var hist = _ctrlR.Historial(_idPerfil);
                int cnt = 0;
                foreach (var r in hist)
                {
                    if (cnt++ >= 7) break;
                    int p = (int)Math.Min(100m, (r.TotalCalorias / _metaCal) * 100m);
                    dgvHist.Rows.Add(
                     r.Fecha.ToString("yyyy-MM-dd"),
                     r.TotalCalorias.ToString("N0"),
                    _metaCal,
                    $"{p}%");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

