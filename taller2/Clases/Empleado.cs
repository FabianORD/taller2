using System;
using System.Collections.Generic;
using System.Text;

namespace taller2.Clases
{
    public abstract class Empleado : IEmpleado
    {
        public string Nombre { get; protected set; }
        public double SalarioBase { get; protected set; }
        public double SalarioBruto { get; protected set; }
        public double Descuentos { get; protected set; }
        public double SalarioNeto { get; protected set; }

        public Empleado(string nombre, double salarioBase)
        {
            Nombre = nombre;
            SalarioBase = salarioBase < 0 ? 0 : salarioBase;
            SalarioBruto = 0;
            Descuentos = 0;
            SalarioNeto = 0;
        }
                
        public abstract void CalcularSalarioBruto();
        public abstract void CalcularDescuentos();
        public abstract void CalcularSalarioNeto();
               
        public virtual void MostrarInformacion()
        {            
            Console.WriteLine($"Empleado: {Nombre}");
            Console.WriteLine($"Salario Base: {SalarioBase:C}");
            Console.WriteLine($"Salario Bruto: {SalarioBruto:C}");
            Console.WriteLine($"Descuentos: {Descuentos:C}");
            Console.WriteLine($"Salario Neto: {SalarioNeto:C}");
            
        }
    }
}