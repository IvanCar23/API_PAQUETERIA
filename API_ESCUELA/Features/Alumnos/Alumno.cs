namespace API_ESCUELA.Features.Alumnos;

public class Alumno
{
    public int Matricula { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly FecNacimiento { get; set; }
    public bool IsActivo { get; set; }
    public DateTime FecRegistro { get; set; }
}
