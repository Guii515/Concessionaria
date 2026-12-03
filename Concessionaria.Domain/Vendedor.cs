using Concessionaria.Domain.Base;

namespace Concessionaria.Domain
{
    public class Vendedor : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Comissao { get; set; }
        public int ConcessionariaId { get; set; }
        public Concessionaria Concessionaria { get; set; } = null!;
        public List<Venda> Vendas { get; set; } = new();
    }
}
