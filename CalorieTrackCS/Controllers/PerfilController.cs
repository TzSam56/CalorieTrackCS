using CalorieTrackCS.DAL;
using CalorieTrackCS.Models;
namespace CalorieTrackCS.Controllers;

public class PerfilController
{
    private readonly PerfilDAL _dal = new PerfilDAL();
    public Perfil PorUsuario(int id) => _dal.PorUsuario(id);
    public List<Perfil> ObtenerTodos() => _dal.Listar();
    public void Guardar(Perfil p)
    {
        if (p.IdPerfil == 0) _dal.Insertar(p);
        else
            _dal.Actualizar(p);
    }
}