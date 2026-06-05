using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace CalorieTrackCS.Models
{
    public class RegistroDiario
    {
        public int IdRegistro { get; set; }
        public int IdPerfil { get; set; }
        public DateTime Fecha { get; set; }
        public decimal TotalCalorias { get; set; }
        public string Notas { get; set; }
    }
}