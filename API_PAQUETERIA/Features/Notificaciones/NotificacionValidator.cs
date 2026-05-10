using FluentValidation;

namespace API_PAQUETERIA.Features.Notificaciones;

public class CrearNotificacionValidator : AbstractValidator<CrearNotificacionDTO>
{
    public CrearNotificacionValidator()
    {
        RuleFor(x => x.IdPaquete)
            .GreaterThan(0).WithMessage("El paquete es requerido");

        RuleFor(x => x.Mensaje)
            .NotEmpty().WithMessage("El mensaje es requerido")
            .MaximumLength(320).WithMessage("El mensaje no puede tener más de 320 caracteres");
    }
}