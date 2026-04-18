using Dapper;
using FluentValidation;
using API_ESCUELA.Common;

namespace API_ESCUELA.Features.Alumnos;

public class AlumnoService(Data.DbContext db, IValidator<CrearAlumnoDTO> crearValidator, IValidator<ActualizarAlumnoDTO> actualizarValidator)
{
    private readonly Data.DbContext _db = db;
    private readonly IValidator<CrearAlumnoDTO> _crearValidator = crearValidator;
    private readonly IValidator<ActualizarAlumnoDTO> _actualizarValidator = actualizarValidator;

    public async Task<ApiResponse<IEnumerable<Alumno>>> ObtenerTodos()
    {
        using var connection = _db.CreateConnection();
        var sql = "SELECT Matricula, Nombre, Apellidos, FecNacimiento, IsActivo, FecRegistro FROM ALUMNO";
        var alumnos = await connection.QueryAsync<Alumno>(sql);
        return ApiResponse<IEnumerable<Alumno>>.Ok(alumnos);
    }

    public async Task<ApiResponse<Alumno>> ObtenerPorMatricula(int matricula)
    {
        using var connection = _db.CreateConnection();
        var sql = "SELECT Matricula, Nombre, Apellidos, FecNacimiento, IsActivo, FecRegistro FROM ALUMNO WHERE Matricula = @Matricula";
        var alumno = await connection.QueryFirstOrDefaultAsync<Alumno>(sql, new { Matricula = matricula });

        if (alumno == null)
            return ApiResponse<Alumno>.Error("Alumno no encontrado");

        return ApiResponse<Alumno>.Ok(alumno);
    }

    public async Task<ApiResponse<Alumno>> Crear(CrearAlumnoDTO dto)
    {
        dto.Nombre = StringNormalizer.Normalize(dto.Nombre);
        dto.Apellidos = StringNormalizer.Normalize(dto.Apellidos);

        var validacion = await _crearValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<Alumno>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();
        var sql = @"INSERT INTO ALUMNO (Nombre, Apellidos, FecNacimiento, IsActivo, FecRegistro)
                    VALUES (@Nombre, @Apellidos, @FecNacimiento, 1, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";
        var matricula = await connection.QuerySingleAsync<int>(sql, new
        {
            dto.Nombre,
            dto.Apellidos,
            dto.FecNacimiento
        });

        return ApiResponse<Alumno>.Ok(new Alumno
        {
            Matricula = matricula,
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            FecNacimiento = dto.FecNacimiento,
            IsActivo = true,
            FecRegistro = DateTime.Now
        });
    }

    public async Task<ApiResponse<string>> Actualizar(int matricula, ActualizarAlumnoDTO dto)
    {
        dto.Nombre = StringNormalizer.Normalize(dto.Nombre);
        dto.Apellidos = StringNormalizer.Normalize(dto.Apellidos);

        var validacion = await _actualizarValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<string>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();
        var sql = @"UPDATE ALUMNO
                    SET Nombre = @Nombre, Apellidos = @Apellidos,
                        FecNacimiento = @FecNacimiento, IsActivo = @IsActivo
                    WHERE Matricula = @Matricula";
        var rows = await connection.ExecuteAsync(sql, new
        {
            dto.Nombre,
            dto.Apellidos,
            dto.FecNacimiento,
            dto.IsActivo,
            Matricula = matricula
        });

        if (rows == 0)
            return ApiResponse<string>.Error("Alumno no encontrado");

        return ApiResponse<string>.Ok("");
    }

    public async Task<ApiResponse<string>> Eliminar(int matricula)
    {
        using var connection = _db.CreateConnection();
        var sql = "DELETE FROM ALUMNO WHERE Matricula = @Matricula";
        var rows = await connection.ExecuteAsync(sql, new { Matricula = matricula });

        if (rows == 0)
            return ApiResponse<string>.Error("Alumno no encontrado");

        return ApiResponse<string>.Ok("");
    }
}
