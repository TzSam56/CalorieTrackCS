using CalorieTrackCS.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
namespace CalorieTrackCS.DAL
{
    public class AlimentoDAL
    {
        public List<Alimento> Listar()
        {
            var l = new List<Alimento>();
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "SELECT * FROM alimentos ORDER BY nombre", cn);
            cn.Open(); using var dr = cmd.ExecuteReader();
            while (dr.Read()) l.Add(Mapear(dr));
            return l;
        }
        public List<Alimento> Buscar(string txt)
        {
            var l = new List<Alimento>();
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "SELECT * FROM alimentos WHERE nombre LIKE @t", cn);
            cmd.Parameters.AddWithValue("@t", $"%{txt}%");
            cn.Open(); using var dr = cmd.ExecuteReader();
            while (dr.Read()) l.Add(Mapear(dr));
            return l;
        }
        public void Insertar(Alimento a)
        {
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "INSERT INTO alimentos(id_grupo,nombre,calorias_100g," +
            "proteinas_g,carbohidratos_g,grasas_g,foto)" +
            " VALUES(@g,@n,@c,@p,@ca,@gr,@f)", cn);
            cmd.Parameters.AddWithValue("@g", a.IdGrupo);
            cmd.Parameters.AddWithValue("@n", a.Nombre);
            cmd.Parameters.AddWithValue("@c", a.Calorias100g);
            cmd.Parameters.AddWithValue("@p", a.ProteinasG);
            cmd.Parameters.AddWithValue("@ca", a.CarbohidratosG);
            cmd.Parameters.AddWithValue("@gr", a.GrasasG);
            cmd.Parameters.AddWithValue("@f", a.Foto ?? (object)DBNull.Value);
            cn.Open(); cmd.ExecuteNonQuery();
        }
        public void Actualizar(Alimento a)
        {
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "UPDATE alimentos SET id_grupo=@g,nombre=@n,calorias_100g=@c," +
            "proteinas_g=@p,carbohidratos_g=@ca,grasas_g=@gr,foto=@f" +
            " WHERE id_alimento=@id", cn);
            cmd.Parameters.AddWithValue("@g", a.IdGrupo);
            cmd.Parameters.AddWithValue("@n", a.Nombre);
            cmd.Parameters.AddWithValue("@c", a.Calorias100g);
            cmd.Parameters.AddWithValue("@p", a.ProteinasG);
            cmd.Parameters.AddWithValue("@ca", a.CarbohidratosG);
            cmd.Parameters.AddWithValue("@gr", a.GrasasG);
            cmd.Parameters.AddWithValue("@f", a.Foto ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@id", a.IdAlimento);
            cn.Open(); cmd.ExecuteNonQuery();
        }
        public void Eliminar(int id)
        {
            using var cn = Conexion.Get();
            using var cmd = new MySqlCommand(
            "DELETE FROM alimentos WHERE id_alimento=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cn.Open(); cmd.ExecuteNonQuery();
        }
        private Alimento Mapear(MySqlDataReader dr) => new Alimento
        {
            IdAlimento = dr.GetInt32("id_alimento"),
            IdGrupo = dr.GetInt32("id_grupo"),
            Nombre = dr.GetString("nombre"),
            Calorias100g = dr.GetDecimal("calorias_100g"),
            ProteinasG = dr.GetDecimal("proteinas_g"),
            CarbohidratosG = dr.GetDecimal("carbohidratos_g"),
            GrasasG = dr.GetDecimal("grasas_g"),
            Foto = dr.IsDBNull(dr.GetOrdinal("foto"))
        ? null : (byte[])dr["foto"]
        };
    }
}