namespace SistemaAsistencia.Features.Departamentos.Dominio.Entidad;

public class Departamento
{
    public int IdDepartamento { get; set; }
    public string Descrip { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
}
