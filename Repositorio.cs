using System.Collections.Generic;
using EjercicioHerencia2.Models;

namespace EjercicioHerencia2.Data
{
    public static class Repositorio
    {
        public static List<Curso> Cursos { get; } = new();
        public static List<Alumno> Alumnos { get; } = new();
        public static List<Docente> Docentes { get; } = new();
        public static List<Inscripcion> Inscripciones { get; } = new();
    }
}
