namespace API_ESCUELA.Features.Alumnos;

public class CrearAlumnoDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly FecNacimiento { get; set; }
}

public class ActualizarAlumnoDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly FecNacimiento { get; set; }
    public bool IsActivo { get; set; } = true;
}
