namespace Concessionaria.App.Models
{
    public class CarroViewModel
    {
        public int Id { get; set; }
        public string Modelo { get; set; } = string.Empty;
        public string NomeMarca { get; set; } = string.Empty;
        public string NomeConcessionaria { get; set; } = string.Empty;
        public int Ano { get; set; }
        public string Cor { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public bool Disponivel { get; set; }
    }
}
