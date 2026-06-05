using CalorieTrackCS.DAL;
using CalorieTrackCS.Models;
using CalorieTrackCS.Session;
namespace CalorieTrackCS.Controllers;

public class UsuarioController
{
    private readonly UsuarioDAL _dal = new UsuarioDAL();
    public bool Login(string u, string p)
    {
        var usr = _dal.Autenticar(u, p);
        if (usr == null) return false;
        SesionUsuario.Instancia.Iniciar(usr); return true;
    }
    public List<Usuario> ObtenerTodos() => _dal.Listar();
    public void Registrar(Usuario u, string pass) => _dal.Insertar(u, pass);
    public void CambiarEstado(int id, bool a) => _dal.CambiarEstado(id, a);
}