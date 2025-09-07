using System.Collections.Generic;

namespace EjercicioHerencia2.Models
{
    public abstract class Curso
    {
        public string Titulo { get; set; } = "";
        public string Categoria { get; set; } = "";
        public Docente Docente { get; set; } = new();
        public int Cupo { get; set; }
        public decimal Costo { get; set; }
        public List<Sesion> Sesiones { get; set; } = new();

        // Cada tipo de curso define cómo se accede
        public abstract string GenerarAcceso();

        // Para que se vea bien en ListBox/DataGrid sin configurar DisplayMember
        public override string ToString()
            => $"{Titulo} | {Categoria} | Docente: {Docente?.Nombre}";
    }
}
