using API_PAQUETERIA.Common;
//using API_ESCUELA.Features.Materias;
using Dapper;
using FluentValidation;

namespace API_PAQUETERIA.Features.Paquetes
{
    public class PaqueteService(Data.DbContext db, IValidator<CrearPaqueteDTO> crearValidator, IValidator<ActualizarPaqueteDTO> actualizarValidator)
    {
        private readonly Data.DbContext _db = db;
        private readonly IValidator<CrearPaqueteDTO> _crearValidator = crearValidator;
        private readonly IValidator<ActualizarPaqueteDTO> _actualizarValidator = actualizarValidator;

        public async Task<ApiResponse<IEnumerable<Paquete>>> ObtenerTodos()
        {
            using var connection = _db.CreateConnection();
            var sql = "SELECT IdPaquete, CodigoRastreo, Estado, IdRemitente, IdDestinatario, IdRepartidor, IsActivo, FecRegistro FROM PAQUETE";
            var paquetes = await connection.QueryAsync<Paquete>(sql);
            return ApiResponse<IEnumerable<Paquete>>.Ok(paquetes);
        }

        public async Task<ApiResponse<Paquete>> ObtenerPorId(int idPaquete)
        {
            using var connection = _db.CreateConnection();
            var sql = "SELECT IdPaquete, CodigoRastreo, Estado, IdRemitente, IdDestinatario, IdRepartidor, IsActivo, FecRegistro FROM PAQUETE WHERE IdPaquete = @IdPaquete";
            var paquete = await connection.QueryFirstOrDefaultAsync<Paquete>(sql, new { IdPaquete = idPaquete });

            if (paquete == null)
                return ApiResponse<Paquete>.Error("Paquete no encontrado");

            return ApiResponse<Paquete>.Ok(paquete);
        }

        public async Task<ApiResponse<Paquete>> Crear(CrearPaqueteDTO dto)
        {
            dto.CodigoRastreo = StringNormalizer.Normalize(dto.CodigoRastreo);

            var validacion = await _crearValidator.ValidateAsync(dto);
            if (!validacion.IsValid)
                return ApiResponse<Paquete>.Error(validacion.Errors.First().ErrorMessage);

            using var connection = _db.CreateConnection();
            var sql = @"INSERT INTO PAQUETE (CodigoRastreo, Estado, IdRemitente, IdDestinatario, IsActivo, FecRegistro)
                    VALUES (@CodigoRastreo, 'Registrado', @IdRemitente, @IdDestinatario, 1, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";

            var idPaquete = await connection.QuerySingleAsync<int>(sql, new
            {
                dto.CodigoRastreo,
                dto.IdRemitente,
                dto.IdDestinatario

            });

            return ApiResponse<Paquete>.Ok(new Paquete
            {
                IdPaquete = idPaquete,
                CodigoRastreo = dto.CodigoRastreo,
                Estado = "Registrado",
                IdRemitente = dto.IdRemitente,
                IdDestinatario = dto.IdDestinatario,
                IsActivo = true,
                FecRegistro = DateTime.Now
            });
        }

        public async Task<ApiResponse<string>> Actualizar(int idPaquete, ActualizarPaqueteDTO dto)
        {
            dto.CodigoRastreo = StringNormalizer.Normalize(dto.CodigoRastreo);

            var validacion = await _actualizarValidator.ValidateAsync(dto);
            if (!validacion.IsValid)
                return ApiResponse<string>.Error(validacion.Errors.First().ErrorMessage);

            using var connection = _db.CreateConnection();
            var sql = @"UPDATE PAQUETE
                    SET CodigoRastreo = @CodigoRastreo,
                        Estado        = @Estado,
                        IdRemitente   = @IdRemitente,
                        IdDestinatario = @IdDestinatario,
                        IdRepartidor  = @IdRepartidor,
                        IsActivo      = @IsActivo
                    WHERE IdPaquete = @IdPaquete";

            var rows = await connection.ExecuteAsync(sql, new
            {
                dto.CodigoRastreo,
                dto.Estado,
                dto.IdRemitente,
                dto.IdDestinatario,
                dto.IdRepartidor,
                dto.IsActivo,
                IdPaquete = idPaquete
            });

            if (rows == 0)
                return ApiResponse<string>.Error("Paquete no encontrado");

            return ApiResponse<string>.Ok("");
        }


        public async Task<ApiResponse<string>> Eliminar(int idPaquete)
        {
            using var connection = _db.CreateConnection();
            var sql = "DELETE FROM PAQUETE WHERE IdPaquete = @IdPaquete";
            var rows = await connection.ExecuteAsync(sql, new { IdPaquete = idPaquete });

            if (rows == 0)
                return ApiResponse<string>.Error("Paquete no encontrado");

            return ApiResponse<string>.Ok("");
        }



    }
}
