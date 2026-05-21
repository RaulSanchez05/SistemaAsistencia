using FluentValidation;
using SistemaAsistencia.Features.Departamentos.Dominio.Dto;

namespace SistemaAsistencia.Features.Alumnos;

public class CrearDepartamentoValidator : AbstractValidator<CrearDepartamentoDTO>
{
    public CrearDepartamentoValidator()
    {
        RuleFor(x => x.Descrip)
            .NotEmpty().WithMessage("La descripcion es requerida")
            .MaximumLength(150).WithMessage("La descripcion no puede tener mas de 150 caracteres");

        RuleFor(x => x.Responsable)
            .NotEmpty().WithMessage("El responsable es requerido")
            .MaximumLength(150).WithMessage("El responsable no puede tener mas de 150 caracteres");
    }
}

public class ActualizarDepartamentoValidator : AbstractValidator<ActualizarDepartamentoDTO>
{
    public ActualizarDepartamentoValidator()
    {
        RuleFor(x => x.Descrip)
            .NotEmpty().WithMessage("La descripcion es requerida")
            .MaximumLength(150).WithMessage("La descripcion no puede tener mas de 150 caracteres");

        RuleFor(x => x.Responsable)
            .NotEmpty().WithMessage("El responsable es requerido")
            .MaximumLength(150).WithMessage("El responsable no puede tener mas de 150 caracteres");
    }
}

