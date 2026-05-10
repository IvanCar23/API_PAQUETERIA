using Dapper;
using FluentValidation;
using API_PAQUETERIA.Common;

namespace API_PAQUETERIA.Features.Notificaciones;

public class NotificacionService(Data.DbContext db, IValidator<CrearNotificacionDTO> crearValidator)
{
    private readonly Data.DbContext _db = db;
    private readonly IValidator<CrearNotificacionDTO> _crearValidator = crearValidator;

    public async Task<ApiResponse<IEnumerable<Notificacion>>> ObtenerTodos()
    {
        using var connection = _db.CreateConnection();
        var sql = "SELECT IdNotificacion, IdPaquete, Mensaje, Estatus, FecEnvio FROM NOTIFICACION";
        var notificaciones = await connection.QueryAsync<Notificacion>(sql);
        return ApiResponse<IEnumerable<Notificacion>>.Ok(notificaciones);
    }

    public async Task<ApiResponse<IEnumerable<Notificacion>>> ObtenerPorPaquete(int idPaquete)
    {
        using var connection = _db.CreateConnection();
        var sql = "SELECT IdNotificacion, IdPaquete, Mensaje, Estatus, FecEnvio FROM NOTIFICACION WHERE IdPaquete = @IdPaquete";
        var notificaciones = await connection.QueryAsync<Notificacion>(sql, new { IdPaquete = idPaquete });
        return ApiResponse<IEnumerable<Notificacion>>.Ok(notificaciones);
    }

    public async Task<ApiResponse<Notificacion>> Crear(CrearNotificacionDTO dto)
    {
        var validacion = await _crearValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<Notificacion>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();
        var sql = @"INSERT INTO NOTIFICACION (IdPaquete, Mensaje, Estatus, FecEnvio)
                    VALUES (@IdPaquete, @Mensaje, 'ENVIADO', GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";

        var idNotificacion = await connection.QuerySingleAsync<int>(sql, new
        {
            dto.IdPaquete,
            dto.Mensaje
        });

        return ApiResponse<Notificacion>.Ok(new Notificacion
        {
            IdNotificacion = idNotificacion,
            IdPaquete = dto.IdPaquete,
            Mensaje = dto.Mensaje,
            Estatus = "ENVIADO",
            FecEnvio = DateTime.Now
        });
    }
}
