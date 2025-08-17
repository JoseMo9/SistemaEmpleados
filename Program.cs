using System;
using System.Collections.Generic;
using SistemaEmpleados;  // usa tu namespace

namespace SistemaEmpleados
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var gerente = new Gerente("María López", 1001, 35000, 50000);
            var dev = new Desarrollador("Carlos Pérez", 2001, 28000, "C#");
            var contador = new Contador("Ana Rodríguez", 3001, 25000, 120, 300);

            var empleados = new List<Empleado> { gerente, dev, contador };

            Console.WriteLine("==== Nómina Anual - Empresa ====\n");

            foreach (var e in empleados)
            {
                e.MostrarInformacion();
                Console.WriteLine($"Salario anual: {e.CalcularSalarioAnual():C2}");
                Console.WriteLine(new string('-', 40));
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
