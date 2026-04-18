using FluentValidation;

namespace API_ESCUELA.Features.Alumnos;

public class CrearAlumnoValidator : AbstractValidator<CrearAlumnoDTO>
{
    public CrearAlumnoValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es requerido").MaximumLength(60).WithMessage("El nombre no puede tener mas de 60 caracteres");
        RuleFor(x => x.Apellidos).NotEmpty().WithMessage("Los apellidos son requeridos").MaximumLength(150).WithMessage("Los apellidos no pueden tener mas de 150 caracteres");

        RuleFor(x => x.FecNacimiento)
            .NotEqual(default(DateOnly)).WithMessage("La fecha de nacimiento es requerida")
            .LessThan(DateOnly.FromDateTime(DateTime.Today)).WithMessage("La fecha de nacimiento debe ser anterior a hoy");
    }
}

public class ActualizarAlumnoValidator : AbstractValidator<ActualizarAlumnoDTO>
{
    public ActualizarAlumnoValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es requerido").MaximumLength(60).WithMessage("El nombre no puede tener mas de 60 caracteres");

        RuleFor(x => x.Apellidos).NotEmpty().WithMessage("Los apellidos son requeridos").MaximumLength(150).WithMessage("Los apellidos no pueden tener mas de 150 caracteres");

        RuleFor(x => x.FecNacimiento)
            .NotEqual(default(DateOnly)).WithMessage("La fecha de nacimiento es requerida")
            .LessThan(DateOnly.FromDateTime(DateTime.Today)).WithMessage("La fecha de nacimiento debe ser anterior a hoy");
    }
}
