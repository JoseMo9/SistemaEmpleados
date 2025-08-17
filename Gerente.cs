using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SistemaEmpleados
{
    public class Gerente : Empleado
    {
        public double BonoAnual { get; set; }

        public Gerente(string nombre, int id, double salarioBase, double bonoAnual)
            : base(nombre, id, salarioBase)
        {
            BonoAnual = bonoAnual;
        }

        public override double CalcularSalarioAnual()
        {
            return (SalarioBase * 12) + BonoAnual;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== Gerente ===");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Salario base mensual: {SalarioBase:C2}");
            Console.WriteLine($"Bono anual: {BonoAnual:C2}");
        }
    }
}

