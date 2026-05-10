using Dapper;
using FluentValidation;
using API_PAQUETERIA.Common;

namespace API_PAQUETERIA.Features.Repartidores;

public class RepartidorService(Data.DbContext db, IValidator<CrearRepartidorDTO> crearValidator, IValidator<ActualizarRepartidorDTO> actualizarValidator)
{
    private readonly Data.DbContext _db = db;
    private readonly IValidator<CrearRepartidorDTO> _crearValidator = crearValidator;
    private readonly IValidator<ActualizarRepartidorDTO> _actualizarValidator = actualizarValidator;

    public async Task<ApiResponse<IEnumerable<Repartidor>>> ObtenerTodos()
    {
        using var connection = _db.CreateConnection();
        var sql = "SELECT IdRepartidor, Nombre, Apellidos, Telefono, IsActivo, FecRegistro FROM REPARTIDOR";
        var repartidores = await connection.QueryAsync<Repartidor>(sql);
        return ApiResponse<IEnumerable<Repartidor>>.Ok(repartidores);
    }

    public async Task<ApiResponse<Repartidor>> ObtenerPorId(int idRepartidor)
    {
        using var connection = _db.CreateConnection();
        var sql = "SELECT IdRepartidor, Nombre, Apellidos, Telefono, IsActivo, FecRegistro FROM REPARTIDOR WHERE IdRepartidor = @IdRepartidor";
        var repartidor = await connection.QueryFirstOrDefaultAsync<Repartidor>(sql, new { IdRepartidor = idRepartidor });

        if (repartidor == null)
            return ApiResponse<Repartidor>.Error("Repartidor no encontrado");

        return ApiResponse<Repartidor>.Ok(repartidor);
    }

    public async Task<ApiResponse<Repartidor>> Crear(CrearRepartidorDTO dto)
    {
        dto.Nombre = StringNormalizer.Normalize(dto.Nombre);
        dto.Apellidos = StringNormalizer.Normalize(dto.Apellidos);
        dto.Telefono = StringNormalizer.Normalize(dto.Telefono);

        var validacion = await _crearValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<Repartidor>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();
        var sql = @"INSERT INTO REPARTIDOR (Nombre, Apellidos, Telefono, IsActivo, FecRegistro)
                    VALUES (@Nombre, @Apellidos, @Telefono, 1, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";

        var idRepartidor = await connection.QuerySingleAsync<int>(sql, new
        {
            dto.Nombre,
            dto.Apellidos,
            dto.Telefono
        });

        return ApiResponse<Repartidor>.Ok(new Repartidor
        {
            IdRepartidor = idRepartidor,
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Telefono = dto.Telefono,
            IsActivo = true,
            FecRegistro = DateTime.Now
        });
    }

    public async Task<ApiResponse<string>> Actualizar(int idRepartidor, ActualizarRepartidorDTO dto)
    {
        dto.Nombre = StringNormalizer.Normalize(dto.Nombre);
        dto.Apellidos = StringNormalizer.Normalize(dto.Apellidos);
        dto.Telefono = StringNormalizer.Normalize(dto.Telefono);

        var validacion = await _actualizarValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<string>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();
        var sql = @"UPDATE REPARTIDOR
                    SET Nombre    = @Nombre,
                        Apellidos = @Apellidos,
                        Telefono  = @Telefono,
                        IsActivo  = @IsActivo
                    WHERE IdRepartidor = @IdRepartidor";

        var rows = await connection.ExecuteAsync(sql, new
        {
            dto.Nombre,
            dto.Apellidos,
            dto.Telefono,
            dto.IsActivo,
            IdRepartidor = idRepartidor
        });

        if (rows == 0)
            return ApiResponse<string>.Error("Repartidor no encontrado");

        return ApiResponse<string>.Ok("");
    }

    public async Task<ApiResponse<string>> Eliminar(int idRepartidor)
    {
        using var connection = _db.CreateConnection();
        var sql = "DELETE FROM REPARTIDOR WHERE IdRepartidor = @IdRepartidor";
        var rows = await connection.ExecuteAsync(sql, new { IdRepartidor = idRepartidor });

        if (rows == 0)
            return ApiResponse<string>.Error("Repartidor no encontrado");

        return ApiResponse<string>.Ok("");
    }
}
