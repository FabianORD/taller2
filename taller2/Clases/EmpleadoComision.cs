using System;
using System.Collections.Generic;
using System.Text;

namespace taller2.Clases
{
    public class EmpleadoComision : Empleado
    {        
        public double TotalVentas { get; private set; }
        public double Comision { get; private set; }
                
        public EmpleadoComision(string nombre, double salarioBase, double totalVentas) : base(nombre, salarioBase)
        {
           
            if (totalVentas >= 0)
            {
                TotalVentas = totalVentas;
            }
            else
            {
                TotalVentas = 0; 
            }

            Comision = 0;
        }
                
        public void CalcularComision()
        {
            Comision = TotalVentas * 0.08; 
        }
                
        public override void CalcularSalarioBruto()
        {
            CalcularComision(); 
            SalarioBruto = SalarioBase + Comision;
        }

        public override void CalcularDescuentos()
        {            
            Descuentos = SalarioBase * 0.04;
        }

        public override void CalcularSalarioNeto()
        {
            SalarioNeto = SalarioBruto - Descuentos;
        }
        public override void MostrarInformacion()
        {
            Console.WriteLine($"Empleado: {Nombre}");
            Console.WriteLine("Tipo: Empleado por Comisión\n");
            Console.WriteLine($"Salario base: ${SalarioBase}");
            Console.WriteLine($"Ventas realizadas: ${TotalVentas}");
            Console.WriteLine($"Comisión: ${Comision}");
            Console.WriteLine($"Descuentos: ${Descuentos}");
            Console.WriteLine($"Salario neto: ${SalarioNeto}");
            Console.WriteLine(".........................................");
        }
    }
}