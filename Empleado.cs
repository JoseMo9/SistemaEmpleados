using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEmpleados
{
    public abstract class Empleado
    {
        public string Nombre { get; set; }
        public int ID { get; set; }
        public double SalarioBase { get; set; } // mensual

        protected Empleado(string nombre, int id, double salarioBase)
        {
            Nombre = nombre;
            ID = id;
            SalarioBase = salarioBase;
        }

        // MÉTODOS ABSTRACTOS que TODAS las hijas deben implementar
        public abstract double CalcularSalarioAnual();
        public abstract void MostrarInformacion();
    }
}
