using System;
using System.Collections.Generic;
using System.Text;

namespace Actividad5EntornosIndividual
{
    public class Internacional : Envio
    {
        public string CodigoAduana { get; set; } = null!;
        public string Pais {  get; set; } = null!;
    }
}
