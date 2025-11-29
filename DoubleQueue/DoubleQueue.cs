using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TurnosHospital_Queue.DoubleQueue
{
    public class DoubleQueue
    {
    private readonly List<Pacientes> _cola = new List<Pacientes>();

        public int Count => _cola.Count;

        public string ObtenerContenido()
        {
            if (Count == 0) return "[]";

            return string.Join(", ", _cola.Select(p => p.ToString()));
        }

        public void AgregarFrente(Pacientes paciente)
        {
            _cola.Insert(0, paciente);
        }
        public void AgregarFinal(Pacientes paciente)
        {
            _cola.Add(paciente);
        }
        public Pacientes EliminarFrente()
        {
            if (Count == 0) throw new InvalidOperationException("La cola está vacía.");
            Pacientes paciente = _cola[0];
            _cola.RemoveAt(0);
            return paciente;
        }
        public Pacientes EliminarFinal()
        {
            if (Count == 0) throw new InvalidOperationException("La cola está vacía.");
            Pacientes paciente = _cola[Count - 1];
            _cola.RemoveAt(Count - 1);
            return paciente;
        }
        public Pacientes Frente => Count > 0 ? _cola[0] : null;
        public Pacientes Final => Count > 0 ? _cola[Count - 1] : null;
    }
}
