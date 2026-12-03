using Concessionaria.Domain.Base;

namespace Concessionaria.Domain
{
    public class Concessionaria : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;
        public string CNPJ { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public List<Carro> Carros { get; set; } = new();
        public List<Vendedor> Vendedores { get; set; } = new();
    }
}
