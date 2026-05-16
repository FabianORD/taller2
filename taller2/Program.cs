
using taller2.Clases;

namespace taller2
{
    class Program
    {
        static void Main(string[] args)
        {            
            List<IEmpleado> listaEmpleados = new List<IEmpleado>();

            listaEmpleados.Add(new EmpleadoTiempoCompleto("Fabián Rojas", 3700000));

            listaEmpleados.Add(new EmpleadoPorHoras("Manuel Quijano", 35000, 180));
                       
            listaEmpleados.Add(new EmpleadoComision("Juan Quintero", 1460000, 7500000));
                                   
            
            Console.WriteLine("Nomina Empresa FABICORP");
            Console.WriteLine("__________________________________");


            foreach (IEmpleado emp in listaEmpleados)
            {                
                emp.CalcularSalarioBruto();
                emp.CalcularDescuentos();
                emp.CalcularSalarioNeto();
                emp.MostrarInformacion();
            }
          
        }
    }
}
