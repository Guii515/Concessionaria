using Concessionaria.Domain.Base;

namespace Concessionaria.Domain
{
    public class Venda : BaseEntity
    {
        public int CarroId { get; set; }
        public Carro Carro { get; set; } = null!;
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public int VendedorId { get; set; }
        public Vendedor Vendedor { get; set; } = null!;
        public DateTime DataVenda { get; set; }
        public decimal Valor { get; set; }
        public string FormaPagamento { get; set; } = string.Empty;
    }
}
