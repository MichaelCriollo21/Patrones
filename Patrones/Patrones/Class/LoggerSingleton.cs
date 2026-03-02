using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones.Patrones.Class
{
    public class LoggerSingleton
    {
        private static LoggerSingleton _instance;
        private static readonly object _lock = new object();

        private LoggerSingleton() { }

        public static LoggerSingleton Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new LoggerSingleton();
                    return _instance;
                }
            }
        }

        public void Log(string mensaje)
        {
            Console.WriteLine($"[LOG]: {mensaje}");
        }
    }
}
