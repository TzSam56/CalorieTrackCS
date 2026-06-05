using CalorieTrackCS.DAL;
using CalorieTrackCS.Models;
using System.Collections.Generic;

namespace CalorieTrackCS.Controllers
{
    public class GrupoAlimenticioController
    {
        private readonly GrupoAlimenticioDAL _dal =
            new GrupoAlimenticioDAL();

        public List<GrupoAlimenticio> ObtenerTodos()
            => _dal.Listar();

        public void Guardar(GrupoAlimenticio g)
        {
            if (g.IdGrupo == 0)
                _dal.Insertar(g);
            else
                _dal.Actualizar(g);
        }

        public void Eliminar(int id)
            => _dal.Eliminar(id);
    }
}
