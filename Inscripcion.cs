using System;
namespace EjercicioHerencia2.Models
{
    public class Inscripcion
    {
        public Alumno Alumno { get; set; } = new();
        public Curso Curso { get; set; } = null!;
        public DateTime FechaInscripcion { get; set; } = DateTime.Now;
    }
}
