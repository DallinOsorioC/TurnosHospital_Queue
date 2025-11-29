using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TurnosHospital_Queue.DoubleQueue
{
    public record Pacientes(int IdPaciente, string Nombre, string Prioridad)
    {
        
        public override string ToString() => $"({IdPaciente}, {Nombre}, {Prioridad})";
    }
}