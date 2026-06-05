using CalorieTrackCS.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace CalorieTrackCS.DAL
{
    public class GrupoAlimenticioDAL
    {
        public List<GrupoAlimenticio> Listar()
        {
            var lista = new List<GrupoAlimenticio>();

            using var cn = Conexion.Get();

            using var cmd = new MySqlCommand(
                "SELECT * FROM grupos_alimenticios ORDER BY nombre", cn);

            cn.Open();

            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new GrupoAlimenticio
                {
                    IdGrupo = dr.GetInt32("id_grupo"),
                    Nombre = dr.GetString("nombre"),
                    Descripcion = dr["descripcion"]?.ToString()
                });
            }

            return lista;
        }

        public void Insertar(GrupoAlimenticio g)
        {
            using var cn = Conexion.Get();

            using var cmd = new MySqlCommand(
                @"INSERT INTO grupos_alimenticios
                  (nombre, descripcion)
                  VALUES(@n,@d)", cn);

            cmd.Parameters.AddWithValue("@n", g.Nombre);
            cmd.Parameters.AddWithValue("@d", g.Descripcion);

            cn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(GrupoAlimenticio g)
        {
            using var cn = Conexion.Get();

            using var cmd = new MySqlCommand(
                @"UPDATE grupos_alimenticios
                  SET nombre=@n,
                      descripcion=@d
                  WHERE id_grupo=@id", cn);

            cmd.Parameters.AddWithValue("@id", g.IdGrupo);
            cmd.Parameters.AddWithValue("@n", g.Nombre);
            cmd.Parameters.AddWithValue("@d", g.Descripcion);

            cn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var cn = Conexion.Get();

            using var cmd = new MySqlCommand(
                "DELETE FROM grupos_alimenticios WHERE id_grupo=@id", cn);

            cmd.Parameters.AddWithValue("@id", id);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}