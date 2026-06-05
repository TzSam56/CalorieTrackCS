using CalorieTrackCS.Models;
namespace CalorieTrackCS.Session
{
    public sealed class SesionUsuario
    {
        private static SesionUsuario _inst;
        public static SesionUsuario Instancia => _inst ??= new SesionUsuario();
        public Usuario UsuarioActual { get; private set; }
        public void Iniciar(Usuario u) => UsuarioActual = u;
        public void Cerrar() => UsuarioActual = null;
        public bool EsAdmin() => UsuarioActual?.Rol == "admin";
        public bool EsOperador() => UsuarioActual?.Rol == "operador";
        public bool PuedeEscribir() => true;
    }
}
