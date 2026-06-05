using CalorieTrackCS.DAL;
using CalorieTrackCS.Models;
namespace CalorieTrackCS.Controllers;

public class RegistroController
{
    private readonly RegistroDiarioDAL _rdal = new RegistroDiarioDAL();
    private readonly DetalleConsumoDAL _ddal = new DetalleConsumoDAL();
    public RegistroDiario ObtenerOCrearHoy(int idPerfil)
    => _rdal.ObtenerOCrear(idPerfil, DateTime.Today);
    public RegistroDiario ObtenerOCrear(int idPerfil, DateTime fecha)
    => _rdal.ObtenerOCrear(idPerfil, fecha);
    public List<RegistroDiario> Historial(int idPerfil)
    => _rdal.Historial(idPerfil);
    public List<DetalleConsumo> DetallesDe(int idRegistro)
    => _ddal.ListarPorRegistro(idRegistro);
    /// <summary>
    /// Agrega consumo calculando calorias = (g/100)*cal100g
    /// y recalcula el total del registro.
    /// </summary>
    public void AgregarConsumo(int idRegistro, Alimento alim,
    decimal cantG, string tiempoComida)
    {
        decimal calCons = (cantG / 100m) * alim.Calorias100g;
        _ddal.Insertar(new DetalleConsumo
        {
            IdRegistro = idRegistro,
            IdAlimento = alim.IdAlimento,
            CantidadG = cantG,
            CaloriasConsumidas = calCons,
            TiempoComida = tiempoComida
        });
        _rdal.RecalcularTotal(idRegistro);
    }
    public void EliminarConsumo(int idConsumo, int idRegistro)
    {
        _ddal.Eliminar(idConsumo);
        _rdal.RecalcularTotal(idRegistro);
    }
}