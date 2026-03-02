using Patrones.Patrones.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones.Patrones.Class
{
    public class VueloObserver
    {
        private List<IObserver> _pasajeros = new List<IObserver>();
        public string Estado { get; private set; }

        public void AgregarObserver(IObserver observer)
        {
            _pasajeros.Add(observer);
        }

        public void RemoverObserver(IObserver observer)
        {
            _pasajeros.Remove(observer);
        }

        public void RetrasarVuelo()
        {
            Estado = "El vuelo ha sido retrasado";
            Notificar();
        }

        public void Notificar()
        {
            foreach (var pasajero in _pasajeros)
            {
                pasajero.Actualizar(Estado);
            }
        }
    }
}
