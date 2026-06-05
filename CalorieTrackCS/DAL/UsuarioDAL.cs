using CalorieTrackCS.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace CalorieTrackCS.DAL
{
    public class UsuarioDAL
    {
        public Usuario Autenticar(string usuario, string password)
        {
            using var cn = Conexion.Get();

            using var cmd = new MySqlCommand(
                @"SELECT *
                  FROM usuarios
                  WHERE usuario = @u
                  AND contrasena = SHA2(@p,256)
                  AND activo = 1", cn);

            cmd.Parameters.AddWithValue("@u", usuario);
            cmd.Parameters.AddWithValue("@p", password);

            cn.Open();

            using var dr = cmd.ExecuteReader();

            if (dr.Read())
                return Mapear(dr);

            return null;
        }

        public List<Usuario> Listar()
        {
            var lista = new List<Usuario>();

            using var cn = Conexion.Get();

            using var cmd = new MySqlCommand(
                "SELECT * FROM usuarios ORDER BY nombre", cn);

            cn.Open();

            using var dr = cmd.ExecuteReader();

            while (dr.Read())
                lista.Add(Mapear(dr));

            return lista;
        }

        public void Insertar(Usuario u, string password)
        {
            using var cn = Conexion.Get();

            using var cmd = new MySqlCommand(
                @"INSERT INTO usuarios
                  (nombre, usuario, contrasena, rol, activo)
                  VALUES
                  (@n, @u, SHA2(@p,256), @r, @a)", cn);

            cmd.Parameters.AddWithValue("@n", u.Nombre);
            cmd.Parameters.AddWithValue("@u", u.UserName);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@r", u.Rol);
            cmd.Parameters.AddWithValue("@a", u.Activo);

            cn.Open();
            cmd.ExecuteNonQuery();
        }

        public void CambiarEstado(int idUsuario, bool activo)
        {
            using var cn = Conexion.Get();

            using var cmd = new MySqlCommand(
                @"UPDATE usuarios
                  SET activo = @a
                  WHERE id_usuario = @id", cn);

            cmd.Parameters.AddWithValue("@a", activo);
            cmd.Parameters.AddWithValue("@id", idUsuario);

            cn.Open();
            cmd.ExecuteNonQuery();
        }

        private Usuario Mapear(MySqlDataReader dr)
        {
            return new Usuario
            {
                IdUsuario = dr.GetInt32("id_usuario"),
                Nombre = dr.GetString("nombre"),
                UserName = dr.GetString("usuario"),
                Rol = dr.GetString("rol"),
                Activo = dr.GetBoolean("activo")
            };
        }
    }
}