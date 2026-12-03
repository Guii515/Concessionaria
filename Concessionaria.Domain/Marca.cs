using Concessionaria.Domain.Base;

namespace Concessionaria.Domain
{
    public class Marca : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;
        public string PaisOrigem { get; set; } = string.Empty;
        public List<Carro> Carros { get; set; } = new();
    }
}
