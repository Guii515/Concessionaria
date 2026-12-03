using Concessionaria.Domain;
using FluentValidation;

namespace Concessionaria.Service.Validators
{
    public class VendaValidator : AbstractValidator<Venda>
    {
        public VendaValidator()
        {
            RuleFor(v => v.Carro)
                .NotNull().WithMessage("Carro deve ser informado!");

            RuleFor(v => v.Cliente)
                .NotNull().WithMessage("Cliente deve ser informado!");

            RuleFor(v => v.Vendedor)
                .NotNull().WithMessage("Vendedor deve ser informado!");

            RuleFor(v => v.DataVenda)
                .LessThanOrEqualTo(DateTime.Now.AddMinutes(1))
                .WithMessage("Data da venda não pode ser futura!");

            RuleFor(v => v.Valor)
                .GreaterThan(0).WithMessage("Valor da venda deve ser maior que zero!");

            RuleFor(v => v.FormaPagamento)
                .NotEmpty().WithMessage("Forma de pagamento deve ser informada!")
                .Length(3, 50).WithMessage("Forma de pagamento deve conter entre 3 e 50 caracteres!");
        }
    }
}
