using Dapper;
using FluentValidation;
using SistemaAsistencia.Common;
using SistemaAsistencia.Data;
using SistemaAsistencia.Features.Departamentos.Dominio.Dto;
using SistemaAsistencia.Features.Departamentos.Dominio.Entidad;


namespace SistemaAsistencia.Features.Departamentos;

public class DepartamentoService
{
    private readonly DbContext _db;
    private readonly IValidator<CrearDepartamentoDTO> _crearValidator;
    private readonly IValidator<ActualizarDepartamentoDTO> _actualizarValidator;

    public DepartamentoService(
        DbContext db,
        IValidator<CrearDepartamentoDTO> crearValidator,
        IValidator<ActualizarDepartamentoDTO> actualizarValidator)
    {
        _db = db;
        _crearValidator = crearValidator;
        _actualizarValidator = actualizarValidator;
    }

    public async Task<ApiResponse<IEnumerable<Departamento>>> ObtenerTodos()
    {
        using var connection = _db.CreateConnection();
        var sql = @"SELECT IdDepartamento, Descrip, Responsable
                    FROM DEPARTAMENTO
                    ORDER BY IdDepartamento";
        var departamentos = await connection.QueryAsync<Departamento>(sql);
        return ApiResponse<IEnumerable<Departamento>>.Ok(departamentos);
    }

    public async Task<ApiResponse<Departamento>> ObtenerPorId(int IdDepartamento)
    {
        using var connection = _db.CreateConnection();
        var sql = @"SELECT IdDepartamento, Descrip, Responsable
                    FROM DEPARTAMENTO
                    WHERE IdDepartamento = @IdDepartamento";
        var departamento = await connection.QueryFirstOrDefaultAsync<Departamento>(sql, new { IdDepartamento });

        if (departamento is null)
            return ApiResponse<Departamento>.Error($"No se encontro el departamento con Id {IdDepartamento}");

        return ApiResponse<Departamento>.Ok(departamento);
    }

    public async Task<ApiResponse<Departamento>> Crear(CrearDepartamentoDTO dto)
    {
        var validacion = await _crearValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<Departamento>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();

        var sql = @"
        INSERT INTO DEPARTAMENTO (Descrip, Responsable)
        VALUES (@Descrip, @Responsable);
        SELECT CAST(SCOPE_IDENTITY() AS INT)
        ";

        var IdDepartamento = await connection.QuerySingleAsync<int>(sql, new
        {
            dto.Descrip,
            dto.Responsable
        });

        return ApiResponse<Departamento>.Ok(new Departamento
        {
            IdDepartamento = IdDepartamento,
            Descrip = dto.Descrip,
            Responsable = dto.Responsable
        }, "Departamento creado correctamente");
    }

    public async Task<ApiResponse<Departamento>> Actualizar(int IdDepartamento, ActualizarDepartamentoDTO dto)
    {
        var validacion = await _actualizarValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<Departamento>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();

        var sql = @"
        UPDATE DEPARTAMENTO
        SET
            Descrip = @Descrip,
            Responsable = @Responsable
        WHERE IdDepartamento = @IdDepartamento";

        var filas = await connection.ExecuteAsync(sql, new
        {
            IdDepartamento = IdDepartamento,
            dto.Descrip,
            dto.Responsable
        });

        if (filas == 0)
            return ApiResponse<Departamento>.Error($"No se encontro un departamento con Id {IdDepartamento}");

        return await ObtenerPorId(IdDepartamento);
    }

    public async Task<ApiResponse<bool>> Eliminar(int IdDepartamento)
    {
        using var connection = _db.CreateConnection();
        var sql = "DELETE FROM DEPARTAMENTO WHERE IdDepartamento = @IdDepartamento";
        var filas = await connection.ExecuteAsync(sql, new { IdDepartamento });

        if (filas == 0)
            return ApiResponse<bool>.Error($"No se encontro el departamento con Id {IdDepartamento}");

        return ApiResponse<bool>.Ok(true, "Departamento eliminado correctamente");
    }
}
