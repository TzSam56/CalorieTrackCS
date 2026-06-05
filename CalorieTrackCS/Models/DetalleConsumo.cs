using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTrackCS.Models
{
    public class DetalleConsumo
    {
        public int IdConsumo { get; set; }
        public int IdRegistro { get; set; }
        public int IdAlimento { get; set; }
        public string NombreAlimento { get; set; } // Solo para interfaz
        public decimal CantidadG { get; set; }
        public decimal CaloriasConsumidas { get; set; }
        public string TiempoComida { get; set; }
    }
}