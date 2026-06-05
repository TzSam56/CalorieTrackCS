using CalorieTrackCS.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
namespace CalorieTrackCS.DAL
{
    public class PerfilDAL
    {
        public Perfil PorUsuario(int idUsr)
        {
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "SELECT * FROM perfiles WHERE id_usuario=@id", cn);
            cmd.Parameters.AddWithValue("@id", idUsr);
            cn.Open(); using var dr = cmd.ExecuteReader();
            if (dr.Read()) return Mapear(dr);
            return null;
        }
        public List<Perfil> Listar()
        {
            var l = new List<Perfil>();
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand("SELECT * FROM perfiles", cn);
            cn.Open(); using var dr = cmd.ExecuteReader();
            while (dr.Read()) l.Add(Mapear(dr));
            return l;
        }
        public void Insertar(Perfil p)
        {
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "INSERT INTO perfiles(id_usuario,peso_kg,estatura_cm," +
            "edad,sexo,meta_calorias,foto) VALUES(@u,@pe,@est,@ed,@s,@m,@f)", cn);
            cmd.Parameters.AddWithValue("@u", p.IdUsuario);
            cmd.Parameters.AddWithValue("@pe", p.PesoKg);
            cmd.Parameters.AddWithValue("@est", p.EstaturaCm);
            cmd.Parameters.AddWithValue("@ed", p.Edad);
            cmd.Parameters.AddWithValue("@s", p.Sexo);
            cmd.Parameters.AddWithValue("@m", p.MetaCalorias);
            cmd.Parameters.AddWithValue("@f", p.Foto ?? (object)DBNull.Value);
            cn.Open(); cmd.ExecuteNonQuery();
        }
        public void Actualizar(Perfil p)
        {
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "UPDATE perfiles SET peso_kg=@pe,estatura_cm=@est," +
            "edad=@ed,sexo=@s,meta_calorias=@m,foto=@f WHERE id_perfil=@id", cn);
            cmd.Parameters.AddWithValue("@pe", p.PesoKg);
            cmd.Parameters.AddWithValue("@est", p.EstaturaCm);
            cmd.Parameters.AddWithValue("@ed", p.Edad);
            cmd.Parameters.AddWithValue("@s", p.Sexo);
            cmd.Parameters.AddWithValue("@m", p.MetaCalorias);
            cmd.Parameters.AddWithValue("@f", p.Foto ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@id", p.IdPerfil);
            cn.Open(); cmd.ExecuteNonQuery();
        }
        private Perfil Mapear(MySqlDataReader dr) => new Perfil
        {
            IdPerfil = dr.GetInt32("id_perfil"),
            IdUsuario = dr.GetInt32("id_usuario"),
            PesoKg = dr.GetDecimal("peso_kg"),
            EstaturaCm = dr.GetDecimal("estatura_cm"),
            Edad = dr.GetInt32("edad"),
            Sexo = dr.GetString("sexo"),
            MetaCalorias = dr.GetInt32("meta_calorias"),
            Foto = dr.IsDBNull(dr.GetOrdinal("foto"))
        ? null : (byte[])dr["foto"]
        };
    }
}
