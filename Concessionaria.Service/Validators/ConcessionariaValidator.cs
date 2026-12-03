using ConcessionariaEntity = Concessionaria.Domain.Concessionaria;
using FluentValidation;

namespace Concessionaria.Service.Validators
{
    public class ConcessionariaValidator : AbstractValidator<ConcessionariaEntity>
    {
        public ConcessionariaValidator()
        {
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("Nome da concessionária deve ser informado!")
                .MaximumLength(100).WithMessage("Nome da concessionária deve conter no máximo 100 caracteres!");

            RuleFor(c => c.CNPJ)
                .NotEmpty().WithMessage("CNPJ deve ser informado!")
                .Length(14, 18).WithMessage("CNPJ deve conter entre 14 e 18 caracteres!");

            RuleFor(c => c.Endereco)
                .NotEmpty().WithMessage("Endereço deve ser informado!")
                .MaximumLength(150).WithMessage("Endereço deve conter no máximo 150 caracteres!");
        }
    }
}
