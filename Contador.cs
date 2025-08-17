using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SistemaEmpleados
{
    public class Contador : Empleado
    {
        public int HorasExtras { get; set; }          // horas anuales
        public double PagoPorHoraExtra { get; set; }  // valor por hora

        public Contador(string nombre, int id, double salarioBase, int horasExtras, double pagoPorHoraExtra)
            : base(nombre, id, salarioBase)
        {
            HorasExtras = horasExtras;
            PagoPorHoraExtra = pagoPorHoraExtra;
        }

        public override double CalcularSalarioAnual()
        {
            double pagoExtras = HorasExtras * PagoPorHoraExtra;
            return (SalarioBase * 12) + pagoExtras;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== Contador ===");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Salario base mensual: {SalarioBase:C2}");
            Console.WriteLine($"Horas extras: {HorasExtras}");
            Console.WriteLine($"Pago por hora extra: {PagoPorHoraExtra:C2}");
        }
    }
}
