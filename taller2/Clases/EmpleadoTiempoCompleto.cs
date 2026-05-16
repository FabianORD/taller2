using System;
using System.Collections.Generic;
using System.Text;

namespace taller2.Clases
{
    public class EmpleadoTiempoCompleto : Empleado
    {        
        public double Bonificacion { get; private set; }
                
        public EmpleadoTiempoCompleto(string nombre, double salarioBase) : base(nombre, salarioBase)
        {
            Bonificacion = 0;
        }
               
        public void CalcularBonificacion()
        {
            Bonificacion = SalarioBase * 0.10; 
        }

        public override void CalcularSalarioBruto()
        {
            CalcularBonificacion(); 
            SalarioBruto = SalarioBase + Bonificacion;
        }

        public override void CalcularDescuentos()
        {
            double salud = SalarioBase * 0.04;  
            double pension = SalarioBase * 0.04; 
            Descuentos = salud + pension;
        }

        public override void CalcularSalarioNeto()
        {
            SalarioNeto = SalarioBruto - Descuentos;
        }
               
        public override void MostrarInformacion()
        {
            Console.WriteLine($"Empleado: {Nombre}");
            Console.WriteLine("Tipo: Empleado Tiempo Completo\n");
            Console.WriteLine($"Salario base: ${SalarioBase}");
            Console.WriteLine($"Bonificación (10%): ${Bonificacion}");
            Console.WriteLine($"Descuentos: ${Descuentos}");
            Console.WriteLine($"Salario neto: ${SalarioNeto}");
            Console.WriteLine("........................................");
        }
    }
}