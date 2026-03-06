using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlClima
{
    public class RegistroClima
    {
        public DateTime Fecha { get; set; }
        public double TempMax { get; set; }
        public double TempMin { get; set; }

        public RegistroClima(DateTime fecha, double tempMax, double tempMin) 
        {
            Fecha = fecha;
            TempMax = tempMax;
            TempMin = tempMin;
        }
    }
}
