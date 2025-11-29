using TurnosHospital_Queue.DoubleQueue;

internal class Program
{
    private static void Main(string[] args)
    {
        var turnoUrgencias = new DoubleQueue();

        Console.WriteLine("SIMULACIÓN DE ATENCIÓN EN URGENCIAS");
        Console.WriteLine($"[ESTADO INICIAL] Cola vacía: {turnoUrgencias.ObtenerContenido()}");
        Console.WriteLine(new string('=', 60));

        // Secuencia de operaciones a realizar
        var acciones = new List<(string accion, Pacientes paciente, bool esRetiro)>
{
    ("Insertar al inicio", new Pacientes(1, "Ana", "alta"), false),
    ("Insertar al final", new Pacientes(2, "Luis", "baja"), false),
    ("Insertar al inicio", new Pacientes(3, "María", "alta"), false),
    ("Insertar al final", new Pacientes(4, "Carlos", "media"), false),
    ("Retirar desde el inicio", null, true),
    ("Insertar al inicio", new Pacientes(5, "Jorge", "alta"), false),
    ("Retirar desde el final", null, true)
};

        int contador = 1;

        foreach (var item in acciones)
        {
            string registro = $"Movimiento {contador}: {item.accion}";
            Pacientes pacienteProcesado = item.paciente;

            try
            {
                if (item.esRetiro)
                {
                    if (item.accion.Contains("inicio"))
                    {
                        pacienteProcesado = turnoUrgencias.EliminarFrente();
                        registro += $" -> Pacientes retirado: {pacienteProcesado}";
                    }
                    else
                    {
                        pacienteProcesado = turnoUrgencias.EliminarFinal();
                        registro += $" -> Pacientes retirado: {pacienteProcesado}";
                    }
                }
                else
                {
                    if (item.accion.Contains("inicio"))
                    {
                        turnoUrgencias.AgregarFrente(item.paciente);
                    }
                    else
                    {
                        turnoUrgencias.AgregarFinal(item.paciente);
                    }
                    registro += $" -> Pacientes agregado: {item.paciente}";
                }

                Console.WriteLine(registro);
                Console.WriteLine($"\tEstado actual de la cola: {turnoUrgencias.ObtenerContenido()}");
                Console.WriteLine($"\tPrimer paciente: {turnoUrgencias.Frente?.Nombre ?? "-"} | Último paciente: {turnoUrgencias.Final?.Nombre ?? "-"}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
            }

            Console.WriteLine(new string('=', 60));
            contador++;
        }

        Console.WriteLine("\n--- ESTADO FINAL DE LA COLA ---");
        Console.WriteLine($"Contenido completo: {turnoUrgencias.ObtenerContenido()}");
        Console.WriteLine($"Próximo paciente a atender: {turnoUrgencias.Frente}");
        Console.WriteLine($"Último paciente en espera: {turnoUrgencias.Final}");
    }
}
