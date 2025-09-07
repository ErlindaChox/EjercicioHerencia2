using System;

namespace EjercicioHerencia2.Models
{
    public class CursoVirtual : Curso
    {
        public string Plataforma { get; set; } = "Zoom";
        public string Enlace { get; set; } = "";
        public string CodigoAcceso { get; set; } = "";

        public override string GenerarAcceso()
        {
            var extra = string.IsNullOrWhiteSpace(CodigoAcceso) ? "" : $" (código: {CodigoAcceso})";
            return $"Conéctate en {Plataforma}: {Enlace}{extra}";
        }
    }
}

