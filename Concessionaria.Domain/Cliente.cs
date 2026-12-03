using Concessionaria.Domain.Base;

namespace Concessionaria.Domain
{
    public class Cliente : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public List<Venda> Vendas { get; set; } = new();
    }
}
