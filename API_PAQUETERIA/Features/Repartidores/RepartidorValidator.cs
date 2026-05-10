using FluentValidation;

namespace API_PAQUETERIA.Features.Repartidores;

public class CrearRepartidorValidator : AbstractValidator<CrearRepartidorDTO>
{
    public CrearRepartidorValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(60).WithMessage("El nombre no puede tener más de 60 caracteres");

        RuleFor(x => x.Apellidos)
            .NotEmpty().WithMessage("Los apellidos son requeridos")
            .MaximumLength(150).WithMessage("Los apellidos no pueden tener más de 150 caracteres");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es requerido")
            .MaximumLength(15).WithMessage("El teléfono no puede tener más de 15 caracteres");
    }
}

public class ActualizarRepartidorValidator : AbstractValidator<ActualizarRepartidorDTO>
{
    public ActualizarRepartidorValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(60).WithMessage("El nombre no puede tener más de 60 caracteres");

        RuleFor(x => x.Apellidos)
            .NotEmpty().WithMessage("Los apellidos son requeridos")
            .MaximumLength(150).WithMessage("Los apellidos no pueden tener más de 150 caracteres");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es requerido")
            .MaximumLength(15).WithMessage("El teléfono no puede tener más de 15 caracteres");
    }
}
