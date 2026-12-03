using Concessionaria.Domain;
using FluentValidation;

namespace Concessionaria.Service.Validators
{
    public class VendedorValidator : AbstractValidator<Vendedor>
    {
        public VendedorValidator()
        {
            RuleFor(v => v.Nome)
                .NotEmpty().WithMessage("Nome do vendedor deve ser informado!")
                .MaximumLength(100).WithMessage("Nome deve conter no máximo 100 caracteres!");

            RuleFor(v => v.CPF)
                .NotEmpty().WithMessage("CPF deve ser informado!")
                .Length(11, 14).WithMessage("CPF deve conter entre 11 e 14 caracteres!");

            RuleFor(v => v.Telefone)
                .NotEmpty().WithMessage("Telefone deve ser informado!")
                .MaximumLength(20).WithMessage("Telefone deve conter no máximo 20 caracteres!");

            RuleFor(v => v.Email)
                .NotEmpty().WithMessage("E-mail deve ser informado!")
                .EmailAddress().WithMessage("E-mail inválido!")
                .MaximumLength(100).WithMessage("E-mail deve conter no máximo 100 caracteres!");

            RuleFor(v => v.Comissao)
                .InclusiveBetween(0, 100).WithMessage("Comissão deve estar entre 0% e 100%!");

            RuleFor(v => v.Concessionaria)
                .NotNull().WithMessage("Concessionária deve ser informada!");
        }
    }
}
