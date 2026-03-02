using Patrones.Class;
using Patrones.Context;
using Patrones.Patrones.Class;

class Program
{
    static void Main(string[] args)
    {
        // Strategy
        var context = new CheckInContext();
        context.SetStrategy(new CheckInOnline());
        context.EjecutarCheckIn("Michael");

        // Singleton
        LoggerSingleton.Instance.Log("Check-in realizado correctamente");

        // Observer
        var vuelo = new VueloObserver();
        var pasajero1 = new Pasajero("Michael");
        var pasajero2 = new Pasajero("Alejandro");

        vuelo.AgregarObserver(pasajero1);
        vuelo.AgregarObserver(pasajero2);

        vuelo.RetrasarVuelo();
    }
}