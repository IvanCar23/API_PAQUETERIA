using FluentValidation;

namespace API_PAQUETERIA.Features.Clientes;

public class CrearClienteValidator : AbstractValidator<CrearClienteDTO>
{
    public CrearClienteValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es requerido").MaximumLength(60).WithMessage("El nombre no puede tener mas de 60 caracteres");
        RuleFor(x => x.Apellidos).NotEmpty().WithMessage("Los apellidos son requeridos").MaximumLength(150).WithMessage("Los apellidos no pueden tener mas de 150 caracteres");
        RuleFor(x => x.Telefono).NotEmpty().WithMessage("El telefono es requerido").MaximumLength(20).WithMessage("El telefono no puede tener mas de 20 caracteres");
        RuleFor(x => x.Email).NotEmpty().WithMessage("El email es requerido").MaximumLength(100).WithMessage("El email no puede tener mas de 100 caracteres").EmailAddress().WithMessage("El email no es valido");
        RuleFor(x => x.Direccion).NotEmpty().WithMessage("La direccion es requerida").MaximumLength(200).WithMessage("La direccion no puede tener mas de 200 caracteres");


    }
}

public class ActualizarClienteValidator : AbstractValidator<ActualizarClienteDTO>
{
    public ActualizarClienteValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es requerido").MaximumLength(60).WithMessage("El nombre no puede tener mas de 60 caracteres");

        RuleFor(x => x.Apellidos).NotEmpty().WithMessage("Los apellidos son requeridos").MaximumLength(150).WithMessage("Los apellidos no pueden tener mas de 150 caracteres");

        RuleFor(x => x.Telefono).NotEmpty().WithMessage("El telefono es requerido").MaximumLength(20).WithMessage("El telefono no puede tener mas de 20 caracteres");

        RuleFor(x => x.Email).NotEmpty().WithMessage("El email es requerido").MaximumLength(100).WithMessage("El email no puede tener mas de 100 caracteres").EmailAddress().WithMessage("El email no es valido");

        RuleFor(x => x.Direccion).NotEmpty().WithMessage("La direccion es requerida").MaximumLength(200).WithMessage("La direccion no puede tener mas de 200 caracteres");

    }
}
