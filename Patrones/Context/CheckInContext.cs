using Patrones.Patrones.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones.Context
{
    public class CheckInContext
    {
        private ICheckInStrategy _strategy;

        public void SetStrategy(ICheckInStrategy strategy)
        {
            _strategy = strategy;
        }

        public void EjecutarCheckIn(string pasajero)
        {
            _strategy.RealizarCheckIn(pasajero);
        }
    }
}
