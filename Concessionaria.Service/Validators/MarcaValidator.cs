using Concessionaria.Domain;
using FluentValidation;

namespace Concessionaria.Service.Validators
{
    public class MarcaValidator : AbstractValidator<Marca>
    {
        public MarcaValidator()
        {
            RuleFor(m => m.Nome)
                .NotEmpty().WithMessage("Nome da marca deve ser informado!")
                .MaximumLength(60).WithMessage("Nome da marca deve conter no máximo 60 caracteres!");

            RuleFor(m => m.PaisOrigem)
                .NotEmpty().WithMessage("País de origem deve ser informado!")
                .MaximumLength(60).WithMessage("País de origem deve conter no máximo 60 caracteres!");
        }
    }
}
