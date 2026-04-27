using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Caja
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public double Peso { get; set; }
        public Caja Siguiente { get; set; } 

        public Caja(string codigo, string descripcion, double peso)
        {
            Codigo = codigo;
            Descripcion = descripcion;
            Peso = peso;
            Siguiente = null;
        }

        public override string ToString()
        {
            return $" {Codigo} | {Descripcion} | Peso: {Peso}kg]";
        }
    }
}
