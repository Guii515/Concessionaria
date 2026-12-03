using Concessionaria.Domain.Base;

namespace Concessionaria.Domain
{
    public class Carro : BaseEntity
    {
        public int MarcaId { get; set; }
        public Marca Marca { get; set; } = null!;
        public int ConcessionariaId { get; set; }
        public Concessionaria Concessionaria { get; set; } = null!;
        public string Modelo { get; set; } = string.Empty;
        public int Ano { get; set; }
        public string Cor { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public bool Disponivel { get; set; } = true;
    }
}
