using Concessionaria.Domain;
using FluentValidation;

namespace Concessionaria.Service.Validators
{
    public class CarroValidator : AbstractValidator<Carro>
    {
        public CarroValidator()
        {
            RuleFor(c => c.Marca)
                .NotNull().WithMessage("Marca deve ser informada!");

            RuleFor(c => c.Concessionaria)
                .NotNull().WithMessage("Concessionária deve ser informada!");

            RuleFor(c => c.Modelo)
                .NotEmpty().WithMessage("Modelo deve ser informado!")
                .MaximumLength(80).WithMessage("Modelo deve conter no máximo 80 caracteres!");

            RuleFor(c => c.Ano)
                .InclusiveBetween(1950, DateTime.Now.Year + 1)
                .WithMessage($"Ano deve estar entre 1950 e {DateTime.Now.Year + 1}!");

            RuleFor(c => c.Cor)
                .NotEmpty().WithMessage("Cor deve ser informada!")
                .MaximumLength(40).WithMessage("Cor deve conter no máximo 40 caracteres!");

            RuleFor(c => c.Preco)
                .GreaterThan(0).WithMessage("Preço deve ser maior que zero!");
        }
    }
}
