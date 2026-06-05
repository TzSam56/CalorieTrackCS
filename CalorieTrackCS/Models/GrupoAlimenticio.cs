using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTrackCS.Models
{
    public class GrupoAlimenticio
    {
        public int IdGrupo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public override string ToString() => Nombre;
    }
}
