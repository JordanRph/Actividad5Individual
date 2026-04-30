using System;
using System.Collections.Generic;
using System.Text;

namespace Actividad5EntornosIndividual
{
    public abstract class Envio
    {
        public string Codigo { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public double Peso {  get; set; }
        public Repartidor? Repartidor { get; set; }
    }
}
