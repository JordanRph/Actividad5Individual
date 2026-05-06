using System;
using System.Collections.Generic;
using System.Text;

namespace Actividad5EntornosIndividual
{
    public class Repartidor
    {
        public string Dni { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public List<Envio> Envios { get; set; } = [];
        public void ActualizarEstado()
        {

        }
    }
}
