using Concessionaria.Domain;
using FluentValidation;

namespace Concessionaria.Service.Validators
{
    public class ClienteValidator : AbstractValidator<Cliente>
    {
        public ClienteValidator()
        {
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("Nome do cliente deve ser informado!")
                .MaximumLength(100).WithMessage("Nome deve conter no máximo 100 caracteres!");

            RuleFor(c => c.CPF)
                .NotEmpty().WithMessage("CPF deve ser informado!")
                .Length(11, 14).WithMessage("CPF deve conter entre 11 e 14 caracteres!");

            RuleFor(c => c.Telefone)
                .NotEmpty().WithMessage("Telefone deve ser informado!")
                .MaximumLength(20).WithMessage("Telefone deve conter no máximo 20 caracteres!");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("E-mail deve ser informado!")
                .EmailAddress().WithMessage("E-mail inválido!")
                .MaximumLength(100).WithMessage("E-mail deve conter no máximo 100 caracteres!");

            RuleFor(c => c.Endereco)
                .NotEmpty().WithMessage("Endereço deve ser informado!")
                .MaximumLength(150).WithMessage("Endereço deve conter no máximo 150 caracteres!");
        }
    }
}
