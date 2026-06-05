using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTrackCS.Models
{
    public class Perfil
    {
        public int IdPerfil { get; set; }
        public int IdUsuario { get; set; }
        public decimal PesoKg { get; set; }
        public decimal EstaturaCm { get; set; }
        public int Edad { get; set; }
        public string Sexo { get; set; }
        public int MetaCalorias { get; set; }
        public byte[] Foto { get; set; }

        /// <summary>TMB Mifflin-St Jeor.</summary>
        public double CalcularTMB()
        {
            double b = 10 * (double)PesoKg + 6.25 * (double)EstaturaCm - 5 * Edad;
            return Sexo == "M" ? b + 5 : b - 161;
        }
    }
}