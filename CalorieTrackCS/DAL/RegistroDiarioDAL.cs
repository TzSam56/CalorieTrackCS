using CalorieTrackCS.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
namespace CalorieTrackCS.DAL
{
    public class RegistroDiarioDAL
    {
        public RegistroDiario ObtenerOCrear(int idPerfil, DateTime fecha)
        {
            string fechaStr = fecha.ToString("yyyy-MM-dd");
            using (var cn = Conexion.Get())
            {
                using var cmd = new MySqlCommand(
                "SELECT * FROM registros_diarios" +
               " WHERE id_perfil=@p AND fecha=@f", cn);
                cmd.Parameters.AddWithValue("@p", idPerfil);
                cmd.Parameters.AddWithValue("@f", fechaStr);
                cn.Open(); using var dr = cmd.ExecuteReader();
                if (dr.Read()) return Mapear(dr);
            }
            // No existe — crear
            using (var cn = Conexion.Get())
            {
                using var cmd = new MySqlCommand(
                "INSERT INTO registros_diarios(id_perfil,fecha,total_calorias)" +
               " VALUES(@p,@f,0)", cn);
                cmd.Parameters.AddWithValue("@p", idPerfil);
                cmd.Parameters.AddWithValue("@f", fechaStr);
                cn.Open(); cmd.ExecuteNonQuery();
                return new RegistroDiario
                {
                    IdRegistro = (int)cmd.LastInsertedId,
                    IdPerfil = idPerfil,
                    Fecha = fecha,
                    TotalCalorias = 0
                };
            }
        }
        public void RecalcularTotal(int idRegistro)
        {
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "UPDATE registros_diarios SET total_calorias=" +
            "(SELECT COALESCE(SUM(calorias_consumidas),0)" +
            " FROM detalle_consumo WHERE id_registro=@id)" +
            " WHERE id_registro=@id", cn);
            cmd.Parameters.AddWithValue("@id", idRegistro);
            cn.Open(); cmd.ExecuteNonQuery();
        }
        public List<RegistroDiario> Historial(int idPerfil)
        {
            var l = new List<RegistroDiario>();
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "SELECT * FROM registros_diarios" +
            " WHERE id_perfil=@p ORDER BY fecha DESC", cn);
            cmd.Parameters.AddWithValue("@p", idPerfil);
            cn.Open(); using var dr = cmd.ExecuteReader();
            while (dr.Read()) l.Add(Mapear(dr));
            return l;
        }
        private RegistroDiario Mapear(MySqlDataReader dr) => new RegistroDiario
        {
            IdRegistro = dr.GetInt32("id_registro"),
            IdPerfil = dr.GetInt32("id_perfil"),
            Fecha = dr.GetDateTime("fecha"),
            TotalCalorias = dr.GetDecimal("total_calorias"),
            Notas = dr["notas"].ToString()
        };
    }
}