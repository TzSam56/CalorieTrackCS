using CalorieTrackCS.DAL;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace CalorieTrackCS.Views
{
    public class FrmReportes : Form
    {
        private ComboBox cboRep = new ComboBox
        {
            Width = 320,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private TextBox txtP1 = new TextBox
        {
            Width = 130,
            PlaceholderText = "id_perfil"
        };
        private TextBox txtP2 = new TextBox
        {
            Width = 130,
            PlaceholderText = "fecha AAAA-MM-DD"
        };
        private DataGridView dgv = new DataGridView();
        public FrmReportes()
        {
            Text = "Reportes — CalorieTrack";
            WindowState = FormWindowState.Maximized;
            BackColor = UIConstants.Fondo;
            UIConstants.EstilizarDGV(dgv); dgv.Dock = DockStyle.Fill;
            cboRep.Items.AddRange(new[]{
 "1. Calorías consumidas vs meta (últimos 30 días)",
 "2. Consumo por grupo alimenticio",
 "3. Alimentos más registrados",
 "4. Historial semanal de calorías",
 "5. Detalle de un día por tiempo de comida"});
            cboRep.SelectedIndex = 0;
            var tit = new Label
            {
                Text = "Reportes CalorieTrack",
                Dock = DockStyle.Top,
                Height = 32,
                Font = UIConstants.FontHeader,
                ForeColor = UIConstants.VerdeOscuro,
                Padding = new Padding(8, 4, 0, 0)
            };
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = UIConstants.VerdeClaro,
                Padding = new Padding(8, 8, 0, 0)
            };
            bar.Controls.Add(new Label
            {
                Text = "Reporte:",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            bar.Controls.Add(cboRep);
            bar.Controls.Add(new Label
            {
                Text = "id_perfil:",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            bar.Controls.Add(txtP1);
            bar.Controls.Add(new Label
            {
                Text = "fecha (rep.5):",
                AutoSize = true,
                Font = UIConstants.FontNormal
            });
            bar.Controls.Add(txtP2);
            var btnGen = UIConstants.BotonPrimario("Generar");
            btnGen.BackColor = UIConstants.VerdeOscuro;
            btnGen.Click += (s, e) => Generar();
            bar.Controls.Add(btnGen);
            Controls.AddRange(new Control[] { dgv, bar, tit });
        }
        private void Generar()
        {
            int idx = cboRep.SelectedIndex;
            string sql = idx switch
            {
                0 => "SELECT rd.fecha,rd.total_calorias consumido," +
                "p.meta_calorias meta," +
               "ROUND((rd.total_calorias/p.meta_calorias)*100,1) pct" +
               " FROM registros_diarios rd" +
               " JOIN perfiles p ON p.id_perfil=rd.id_perfil" +
                " WHERE rd.id_perfil=@p ORDER BY rd.fecha DESC LIMIT 30",
                1 => "SELECT ga.nombre grupo,SUM(dc.calorias_consumidas) total_kcal," +
                "COUNT(*) registros" +
               " FROM detalle_consumo dc" +
               " JOIN alimentos a ON a.id_alimento=dc.id_alimento" +
               " JOIN grupos_alimenticios ga ON ga.id_grupo=a.id_grupo" +
               " JOIN registros_diarios rd ON rd.id_registro=dc.id_registro" +
               " WHERE rd.id_perfil=@p GROUP BY ga.id_grupo ORDER BY total_kcal DESC",
            2 => "SELECT a.nombre,COUNT(*) veces,SUM(dc.calorias_consumidas) kcal" +
 " FROM detalle_consumo dc" +
" JOIN alimentos a ON a.id_alimento=dc.id_alimento" +
" JOIN registros_diarios rd ON rd.id_registro=dc.id_registro" +
" WHERE rd.id_perfil=@p GROUP BY a.id_alimento ORDER BY veces DESC LIMIT 15",
           
            3=> "SELECT rd.fecha,rd.total_calorias consumido,p.meta_calorias meta" +
            " FROM registros_diarios rd" +
           " JOIN perfiles p ON p.id_perfil=rd.id_perfil" +
           " WHERE rd.id_perfil=@p" +
           " AND rd.fecha>=DATE_SUB(CURDATE(),INTERVAL 7 DAY) ORDER BY rd.fecha",
                4 => "SELECT dc.tiempo_comida,a.nombre alimento," +
                "dc.cantidad_g gramos,dc.calorias_consumidas kcal" +
               " FROM detalle_consumo dc" +
               " JOIN alimentos a ON a.id_alimento=dc.id_alimento" +
               " JOIN registros_diarios rd ON rd.id_registro=dc.id_registro" +
               " WHERE rd.id_perfil=@p AND rd.fecha=@f ORDER BY dc.tiempo_comida",
                _ => ""
            };
            try
            {
                using var cn = Conexion.Get();
                using var cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@p", int.Parse(txtP1.Text.Trim()));
                if (idx == 4) cmd.Parameters.AddWithValue("@f", txtP2.Text.Trim());
                var da = new MySqlDataAdapter(cmd);
                var dt = new DataTable(); da.Fill(dt);
                dgv.DataSource = dt; UIConstants.EstilizarDGV(dgv);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error SQL",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
