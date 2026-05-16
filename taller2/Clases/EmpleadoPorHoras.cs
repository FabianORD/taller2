using System;
using System.Collections.Generic;
using System.Text;

namespace taller2.Clases
{
    public class EmpleadoPorHoras : Empleado
    {        
        public int HorasTrabajadas { get; private set; }
        public double ValorHora { get; private set; }
        public double HorasExtras { get; private set; }
                
        public EmpleadoPorHoras(string nombre, double valorHora, int horasTrabajadas) : base(nombre, 0)
        {
            ValorHora = valorHora < 0 ? 0 : valorHora;
                        
            if (horasTrabajadas > 0)
            {
                HorasTrabajadas = horasTrabajadas;
            }
            else
            {
                HorasTrabajadas = 1; 
            }

            HorasExtras = 0;
        }
                
        public void CalcularHorasExtras()
        {
            if (HorasTrabajadas > 160)
            {
                int cantidadHorasExtras = HorasTrabajadas - 160;                
                HorasExtras = cantidadHorasExtras * (ValorHora * 0.15);
            }
            else
            {
                HorasExtras = 0;
            }
        }
                
        public override void CalcularSalarioBruto()
        {
            CalcularHorasExtras(); 
                        
            SalarioBruto = (HorasTrabajadas * ValorHora) + HorasExtras;
        }

        public override void CalcularDescuentos()
        {
            
            Descuentos = SalarioBruto * 0.04;
        }

        public override void CalcularSalarioNeto()
        {
            SalarioNeto = SalarioBruto - Descuentos;
        }
        public override void MostrarInformacion()
        {
            Console.WriteLine($"Empleado: {Nombre}");
            Console.WriteLine("Tipo: Empleado por Horas\n");
            Console.WriteLine($"Horas trabajadas: {HorasTrabajadas}");
            Console.WriteLine($"Valor hora: ${ValorHora}");
            Console.WriteLine($"Pago horas extras: ${HorasExtras}");
            Console.WriteLine($"Descuentos: ${Descuentos}");
            Console.WriteLine($"Salario neto: ${SalarioNeto}");
            Console.WriteLine(".......................................");
        }
    }
}