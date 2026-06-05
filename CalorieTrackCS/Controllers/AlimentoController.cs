using CalorieTrackCS.DAL;
using CalorieTrackCS.Models;
using CalorieTrackCS.Session;
using System;
using System.Collections.Generic;
namespace CalorieTrackCS.Controllers;
public class AlimentoController
{
    private readonly AlimentoDAL _dal = new AlimentoDAL();
    public List<Alimento> ObtenerTodos() => _dal.Listar();
    public List<Alimento> Buscar(string t) => _dal.Buscar(t);
    public void Guardar(Alimento a)
    {
        if (a.IdAlimento == 0) _dal.Insertar(a);
        else
            _dal.Actualizar(a);
    }
    public void Eliminar(int id) => _dal.Eliminar(id);
}
