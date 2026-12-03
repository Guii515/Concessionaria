namespace Concessionaria.App.Models
{
    public class VendaViewModel
    {
        public int Id { get; set; }
        public string Carro { get; set; } = string.Empty;
        public string NomeCliente { get; set; } = string.Empty;
        public string NomeVendedor { get; set; } = string.Empty;
        public DateTime DataVenda { get; set; }
        public string FormaPagamento { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }
}
