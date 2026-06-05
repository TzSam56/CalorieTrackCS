using System.Drawing;
using System.Windows.Forms;
namespace CalorieTrackCS
{
    public static class UIConstants
    {
        // ── Colores ──────────────────────────────────
        public static readonly Color VerdeOscuro = Color.FromArgb(0x1B, 0x5E, 0x20);
        public static readonly Color VerdeMedio = Color.FromArgb(0x2E, 0x7D, 0x32);
        public static readonly Color VerdeClaro = Color.FromArgb(0xC8, 0xE6, 0xC9);
        public static readonly Color VerdeAcc = Color.FromArgb(0x66, 0xBB, 0x6A);
        public static readonly Color Naranja = Color.FromArgb(0xE6, 0x51, 0x00);
        public static readonly Color Azul = Color.FromArgb(0x0D, 0x47, 0xA1);
        public static readonly Color Amarillo = Color.FromArgb(0xF9, 0xA8, 0x25);
        public static readonly Color RojoPeligro = Color.FromArgb(0xB7, 0x1C, 0x1C);
        public static readonly Color Fondo = Color.FromArgb(0xF9, 0xFB, 0xF9);
        public static readonly Color TextoOscuro = Color.FromArgb(0x1B, 0x5E, 0x20);
        // ── Tipografía ───────────────────────────────
        public static readonly Font FontTitulo = new Font("Segoe UI", 22,
       FontStyle.Bold);
        public static readonly Font FontHeader = new Font("Segoe UI", 13,
       FontStyle.Bold);
        public static readonly Font FontNormal = new Font("Segoe UI", 12);
        public static readonly Font FontSmall = new Font("Segoe UI", 10);
        public static readonly Font FontMetric = new Font("Segoe UI", 28,
       FontStyle.Bold);
        public static readonly Font FontNum = new Font("Segoe UI", 16,
       FontStyle.Bold);
        // ── Dimensiones ──────────────────────────────
        public const int SidebarW = 185;
        public const int BtnH = 34;
        public const int FotoW = 110;
        public const int FotoH = 110;
        public const int TarjetaW = 190;
        public const int TarjetaH = 90;
        public static Button BotonPrimario(string texto) => new Button
        {
            Text = texto,
            BackColor = VerdeMedio,
            ForeColor = Color.White,
            Font = FontNormal,
            FlatStyle = FlatStyle.Flat,
            Height = BtnH,
            Cursor = Cursors.Hand
        };
        public static Button BotonPeligro(string texto)
        {
            var b = BotonPrimario(texto); b.BackColor = RojoPeligro; return b;
        }
        public static void EstilizarDGV(DataGridView dgv)
        {
            dgv.BackgroundColor = VerdeClaro;
            dgv.GridColor = Color.FromArgb(0xA5, 0xD6, 0xA7);
            dgv.DefaultCellStyle.Font = FontNormal;
            dgv.DefaultCellStyle.SelectionBackColor = VerdeMedio;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = VerdeOscuro;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontHeader;
            dgv.RowTemplate.Height = 26;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        /// <summary>Panel tarjeta de métrica con fondo de color y valor grande.</summary>
 public static Panel TarjetaMetrica(string titulo, ref Label lblValor, Color
color)
        {
            var p = new Panel
            {
                Size = new System.Drawing.Size(TarjetaW, TarjetaH),
                BackColor = color,
                Padding = new Padding(10, 8, 10, 8)
            };
            var lTit = new Label
            {
                Text = titulo,
                Dock = DockStyle.Top,
                Height = 18,
                Font = FontSmall,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            lblValor = new Label
            {
                Text = "--",
                Dock = DockStyle.Fill,
                Font = FontMetric,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            p.Controls.AddRange(new Control[] { lblValor, lTit });
            return p;
        }
    }
}
