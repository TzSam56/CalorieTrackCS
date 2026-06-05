using CalorieTrackCS.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
namespace CalorieTrackCS.DAL
{
    public class DetalleConsumoDAL
    {
        public List<DetalleConsumo> ListarPorRegistro(int idRegistro)
        {
            var l = new List<DetalleConsumo>();
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "SELECT dc.*,a.nombre nombre_alimento" +
            " FROM detalle_consumo dc" +
            " JOIN alimentos a ON a.id_alimento=dc.id_alimento" +
           " WHERE dc.id_registro=@id ORDER BY dc.tiempo_comida", cn);
            cmd.Parameters.AddWithValue("@id", idRegistro);
            cn.Open(); using var dr = cmd.ExecuteReader();
            while (dr.Read()) l.Add(new DetalleConsumo
            {
                IdConsumo = dr.GetInt32("id_consumo"),
                IdRegistro = dr.GetInt32("id_registro"),
                IdAlimento = dr.GetInt32("id_alimento"),
                NombreAlimento = dr.GetString("nombre_alimento"),
                CantidadG = dr.GetDecimal("cantidad_g"),
                CaloriasConsumidas = dr.GetDecimal("calorias_consumidas"),
                TiempoComida = dr.GetString("tiempo_comida")
            });
            return l;
        }
        public void Insertar(DetalleConsumo d)
        {
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "INSERT INTO detalle_consumo(id_registro,id_alimento,cantidad_g," +
            "calorias_consumidas,tiempo_comida) VALUES(@r,@a,@cg,@cc,@tc)", cn);
            cmd.Parameters.AddWithValue("@r", d.IdRegistro);
            cmd.Parameters.AddWithValue("@a", d.IdAlimento);
            cmd.Parameters.AddWithValue("@cg", d.CantidadG);
            cmd.Parameters.AddWithValue("@cc", d.CaloriasConsumidas);
            cmd.Parameters.AddWithValue("@tc", d.TiempoComida);
            cn.Open(); cmd.ExecuteNonQuery();
        }
        public void Eliminar(int id)
        {
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "DELETE FROM detalle_consumo WHERE id_consumo=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cn.Open(); cmd.ExecuteNonQuery();
        }

    }
}

