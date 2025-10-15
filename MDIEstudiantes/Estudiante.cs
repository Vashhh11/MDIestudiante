using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDIEstudiantes
{
    public class Estudiante
    {
        public string Carnet { get; set; }
        public string Nombre { get; set; }
        public List<Asignatura> Asignaturas { get; set; } = new List<Asignatura>();
        public double Promedio => Asignaturas.Count == 0 ? 0.0 : Asignaturas.Average(a => a.Nota);

        public override string ToString() => $"{Carnet} - {Nombre} (Prom: {Promedio:F2})";
    }

    public class Asignatura
    {
        public string Nombre { get; set; }
        public double Nota { get; set; }
    }

    // ---- ALMACÉN COMPARTIDO ----
    public static class DatosCompartidos
    {
        public static List<Estudiante> Estudiantes { get; } = new List<Estudiante>();

        public static Estudiante BuscarPorCarnet(string carnet)
        {
            if (string.IsNullOrWhiteSpace(carnet)) return null;
            var c = carnet.Trim().ToUpper();
            return Estudiantes.FirstOrDefault(e => (e.Carnet ?? "").Trim().ToUpper() == c);
        }
    }
}