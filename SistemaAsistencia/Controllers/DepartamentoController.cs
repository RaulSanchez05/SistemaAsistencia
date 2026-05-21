using Microsoft.AspNetCore.Mvc;
using SistemaAsistencia.Features.Departamentos;
using SistemaAsistencia.Features.Departamentos.Dominio.Dto;

namespace SistemaAsistencia.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartamentoController : ControllerBase
{
    private readonly DepartamentoService _service;

    public DepartamentoController(DepartamentoService service)
    {
        _service = service;
    }

    [HttpGet("ObtenerTodos")]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodos());
    }

    [HttpGet("ObtenerPorId/{IdDepartamento:int}")]
    public async Task<IActionResult> ObtenerPorId(int IdDepartamento)
    {
        return Ok(await _service.ObtenerPorId(IdDepartamento));
    }

    [HttpPost("Crear")]
    public async Task<IActionResult> Crear([FromBody] CrearDepartamentoDTO dto)
    {
        return Ok(await _service.Crear(dto));
    }

    [HttpPut("Actualizar/{IdDepartamento:int}")]
    public async Task<IActionResult> Actualizar(int IdDepartamento, [FromBody] ActualizarDepartamentoDTO dto)
    {
        return Ok(await _service.Actualizar(IdDepartamento, dto));
    }

    [HttpDelete("Eliminar/{IdDepartamento:int}")]
    public async Task<IActionResult> Eliminar(int IdDepartamento)
    {
        return Ok(await _service.Eliminar(IdDepartamento));
    }
}
