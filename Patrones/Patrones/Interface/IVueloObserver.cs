using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones.Patrones.Interface
{
    public interface IVueloObserver
    {
        void AgregarObserver(IObserver observer);
        void RemoverObserver(IObserver observer);
        void Notificar();
    }
}
