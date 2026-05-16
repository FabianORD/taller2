using System;
using System.Collections.Generic;
using System.Text;

namespace taller2.Clases
{
    public interface IEmpleado
    {        
        void CalcularSalarioBruto();
        void CalcularDescuentos();
        void CalcularSalarioNeto();
        void MostrarInformacion();
    }
}