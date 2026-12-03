namespace Concessionaria.App.Models
{
    public class VendedorViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Comissao { get; set; }
        public string NomeConcessionaria { get; set; } = string.Empty;
    }
}
