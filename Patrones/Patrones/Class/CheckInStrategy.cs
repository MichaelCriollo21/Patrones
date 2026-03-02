using Patrones.Patrones.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones.Patrones.Class
{
    public class CheckInOnline : ICheckInStrategy
    {
        public void RealizarCheckIn(string pasajero)
        {
            Console.WriteLine($"Check-in online realizado para {pasajero}");
        }
    }

    public class CheckInAeropuerto : ICheckInStrategy
    {
        public void RealizarCheckIn(string pasajero)
        {
            Console.WriteLine($"Check-in en aeropuerto realizado para {pasajero}");
        }
    }
}
