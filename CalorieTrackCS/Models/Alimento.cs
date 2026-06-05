using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTrackCS.Models
{
    public class Alimento
    {
        public int IdAlimento { get; set; }
        public int IdGrupo { get; set; }
        public string Nombre { get; set; }
        public decimal Calorias100g { get; set; }
        public decimal ProteinasG { get; set; }
        public decimal CarbohidratosG { get; set; }
        public decimal GrasasG { get; set; }
        public byte[] Foto { get; set; }

        public override string ToString() => Nombre;
    }
}
