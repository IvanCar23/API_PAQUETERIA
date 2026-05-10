using API_PAQUETERIA.Features.Paquetes;
using FluentValidation;

namespace API_PAQUETERIA.Features.Paquetes
{
    public class PaqueteValidator
    {

        public class CrearPaqueteValidator : AbstractValidator<CrearPaqueteDTO>
        {
            public CrearPaqueteValidator()
            {
                RuleFor(x => x.CodigoRastreo)
            .NotEmpty().WithMessage("El código de rastreo es requerido")
            .MaximumLength(20).WithMessage("El código no puede tener más de 20 caracteres");

                RuleFor(x => x.IdRemitente)
                    .GreaterThan(0).WithMessage("El remitente es requerido");

                RuleFor(x => x.IdDestinatario)
                    .GreaterThan(0).WithMessage("El destinatario es requerido");

            }
        }

        public class ActualizarPaqueteValidator : AbstractValidator<ActualizarPaqueteDTO>
        {

            private static readonly string[] EstadosValidos =
                ["Registrado", "En tránsito", "En reparto", "Entregado", "No entregado"];

            public ActualizarPaqueteValidator()
            {
                RuleFor(x => x.CodigoRastreo)
                    .NotEmpty().WithMessage("El código de rastreo es requerido")
                    .MaximumLength(20).WithMessage("El código no puede tener más de 20 caracteres");

                RuleFor(x => x.Estado)
                    .NotEmpty().WithMessage("El estado es requerido")
                    .Must(e => EstadosValidos.Contains(e))
                    .WithMessage("Estado inválido. Valores permitidos: Registrado, En tránsito, En reparto, Entregado, No entregado");

                RuleFor(x => x.IdRemitente)
                    .GreaterThan(0).WithMessage("El remitente es requerido");

                RuleFor(x => x.IdDestinatario)
                    .GreaterThan(0).WithMessage("El destinatario es requerido");
            }


        }
    }
}
