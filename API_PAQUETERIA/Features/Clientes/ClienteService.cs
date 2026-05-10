using Dapper;
using FluentValidation;
using API_PAQUETERIA.Common;

namespace API_PAQUETERIA.Features.Clientes;

public class ClienteService(Data.DbContext db, IValidator<CrearClienteDTO> crearValidator, IValidator<ActualizarClienteDTO> actualizarValidator)
{
    private readonly Data.DbContext _db = db;
    private readonly IValidator<CrearClienteDTO> _crearValidator = crearValidator;
    private readonly IValidator<ActualizarClienteDTO> _actualizarValidator = actualizarValidator;

    public async Task<ApiResponse<IEnumerable<Cliente>>> ObtenerTodos()
    {
        using var connection = _db.CreateConnection();
        var sql = "SELECT IdCliente, Nombre, Apellidos, Telefono, Email, Direccion, IsActivo, FecRegistro FROM CLIENTE";
        var clientes = await connection.QueryAsync<Cliente>(sql);
        return ApiResponse<IEnumerable<Cliente>>.Ok(clientes);
    }

    public async Task<ApiResponse<Cliente>> ObtenerPorId(int idCliente)
    {
        using var connection = _db.CreateConnection();
        var sql = "SELECT IdCliente, Nombre, Apellidos, Telefono, Email, Direccion,  IsActivo, FecRegistro FROM CLIENTE WHERE IdCliente = @IdCliente";
        var cliente = await connection.QueryFirstOrDefaultAsync<Cliente>(sql, new { IdCliente = idCliente });

        if (cliente == null)
            return ApiResponse<Cliente>.Error("Cliente no encontrado");

        return ApiResponse<Cliente>.Ok(cliente);
    }

    public async Task<ApiResponse<Cliente>> Crear(CrearClienteDTO dto)
    {
        dto.Nombre = StringNormalizer.Normalize(dto.Nombre);
        dto.Apellidos = StringNormalizer.Normalize(dto.Apellidos);
        dto.Telefono = StringNormalizer.Normalize(dto.Telefono);
        dto.Email = StringNormalizer.Normalize(dto.Email);
        dto.Direccion = StringNormalizer.Normalize(dto.Direccion);

        var validacion = await _crearValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<Cliente>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();
        var sql = @"INSERT INTO CLIENTE (Nombre, Apellidos, Telefono, Email, Direccion,  IsActivo, FecRegistro)
                    VALUES (@Nombre, @Apellidos, @Telefono, @Email, @Direccion, 1, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";
        var idCliente = await connection.QuerySingleAsync<int>(sql, new
        {
            dto.Nombre,
            dto.Apellidos,
            dto.Telefono,
            dto.Email,
            dto.Direccion
        });

        return ApiResponse<Cliente>.Ok(new Cliente
        {
            IdCliente = idCliente,
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Telefono = dto.Telefono,
            Email = dto.Email,
            Direccion = dto.Direccion,
            IsActivo = true,
            FecRegistro = DateTime.Now
        });
    }

    public async Task<ApiResponse<string>> Actualizar(int idCliente, ActualizarClienteDTO dto)
    {
        dto.Nombre = StringNormalizer.Normalize(dto.Nombre);
        dto.Apellidos = StringNormalizer.Normalize(dto.Apellidos);
        dto.Telefono = StringNormalizer.Normalize(dto.Telefono);
        dto.Email = StringNormalizer.Normalize(dto.Email);
        dto.Direccion = StringNormalizer.Normalize(dto.Direccion);

        var validacion = await _actualizarValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<string>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();
        var sql = @"UPDATE CLIENTE
                    SET Nombre = @Nombre, Apellidos = @Apellidos,
                        Telefono = @Telefono, Email= @Email, Direccion= @Direccion IsActivo = @IsActivo
                    WHERE IdCliente = @IdCliente";
        var rows = await connection.ExecuteAsync(sql, new
        {
            dto.Nombre,
            dto.Apellidos,
            dto.Telefono,
            dto.Email,
            dto.Direccion,
            dto.IsActivo,
            IdCliente = idCliente
        });

        if (rows == 0)
            return ApiResponse<string>.Error("Cliente no encontrado");

        return ApiResponse<string>.Ok("");
    }

    public async Task<ApiResponse<string>> Eliminar(int idCliente)
    {
        using var connection = _db.CreateConnection();
        var sql = "DELETE FROM CLIENTE WHERE IdCliente = @IdCliente";
        var rows = await connection.ExecuteAsync(sql, new { IdCliente = idCliente });

        if (rows == 0)
            return ApiResponse<string>.Error("Cliente no encontrado");

        return ApiResponse<string>.Ok("");
    }
}
