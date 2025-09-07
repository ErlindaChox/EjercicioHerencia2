namespace EjercicioHerencia2.Models
{
    public class CursoPresencial  : Curso
    {
        public string Campus { get; set; } = "";
        public string Salon { get; set; } = "";
        public override string GenerarAcceso()
            => $"Dirígete al campus {Campus},salón {Salon}."; 
        }
    }
