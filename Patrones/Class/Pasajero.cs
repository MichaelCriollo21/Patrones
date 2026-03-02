using Patrones.Patrones.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones.Class
{
    public class Pasajero : IObserver
    {
        public string Nombre { get; set; }

        public Pasajero(string nombre)
        {
            Nombre = nombre;
        }

        public void Actualizar(string mensaje)
        {
            Console.WriteLine($"{Nombre} recibió notificación: {mensaje}");
        }
    }
}
