using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SistemaEmpleados
{
    public class Desarrollador : Empleado
    {
        public string LenguajePrincipal { get; set; }

        public Desarrollador(string nombre, int id, double salarioBase, string lenguajePrincipal)
            : base(nombre, id, salarioBase)
        {
            LenguajePrincipal = lenguajePrincipal;
        }

        public override double CalcularSalarioAnual()
        {
            return SalarioBase * 12;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== Desarrollador ===");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Salario base mensual: {SalarioBase:C2}");
            Console.WriteLine($"Lenguaje principal: {LenguajePrincipal}");
        }
    }
}

