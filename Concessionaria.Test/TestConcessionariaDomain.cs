using Concessionaria.Domain;
using Concessionaria.Service.Validators;
using ConcessionariaEntity = Concessionaria.Domain.Concessionaria;

namespace Concessionaria.Test
{
    [TestClass]
    public sealed class TestConcessionariaDomain
    {
        [TestMethod]
        public void TestMarcaValida()
        {
            var marca = new Marca { Nome = "Toyota", PaisOrigem = "Japão" };
            var result = new MarcaValidator().Validate(marca);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void TestConcessionariaValida()
        {
            var concessionaria = new ConcessionariaEntity
            {
                Nome = "Auto Center IFSP",
                CNPJ = "12.345.678/0001-99",
                Endereco = "Av. Brasil, 1000"
            };
            var result = new ConcessionariaValidator().Validate(concessionaria);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void TestCarroValido()
        {
            var marca = new Marca { Id = 1, Nome = "Honda", PaisOrigem = "Japão" };
            var concessionaria = new ConcessionariaEntity { Id = 1, Nome = "Matriz", CNPJ = "12345678000199", Endereco = "Rua A, 10" };
            var carro = new Carro
            {
                Marca = marca,
                MarcaId = marca.Id,
                Concessionaria = concessionaria,
                ConcessionariaId = concessionaria.Id,
                Modelo = "Civic",
                Ano = 2025,
                Cor = "Preto",
                Preco = 150000m,
                Disponivel = true
            };

            var result = new CarroValidator().Validate(carro);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void TestClienteValido()
        {
            var cliente = new Cliente
            {
                Nome = "João Silva",
                CPF = "123.456.789-00",
                Telefone = "(18) 99999-0000",
                Email = "joao@email.com",
                Endereco = "Rua das Flores, 123"
            };

            var result = new ClienteValidator().Validate(cliente);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void TestVendedorValido()
        {
            var concessionaria = new ConcessionariaEntity { Id = 1, Nome = "Matriz", CNPJ = "12345678000199", Endereco = "Rua A, 10" };
            var vendedor = new Vendedor
            {
                Nome = "Maria Souza",
                CPF = "987.654.321-00",
                Telefone = "(18) 98888-1111",
                Email = "maria@concessionaria.com",
                Comissao = 5.5m,
                Concessionaria = concessionaria,
                ConcessionariaId = concessionaria.Id
            };

            var result = new VendedorValidator().Validate(vendedor);
            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void TestVendaValida()
        {
            var marca = new Marca { Id = 1, Nome = "Fiat", PaisOrigem = "Itália" };
            var concessionaria = new ConcessionariaEntity { Id = 1, Nome = "Matriz", CNPJ = "12345678000199", Endereco = "Rua A, 10" };
            var carro = new Carro
            {
                Id = 1,
                Marca = marca,
                MarcaId = 1,
                Concessionaria = concessionaria,
                ConcessionariaId = 1,
                Modelo = "Pulse",
                Ano = 2025,
                Cor = "Prata",
                Preco = 115000m
            };
            var cliente = new Cliente { Id = 1, Nome = "Carlos", CPF = "12345678901", Telefone = "18999990000", Email = "carlos@email.com", Endereco = "Rua B, 20" };
            var vendedor = new Vendedor { Id = 1, Nome = "Ana", CPF = "10987654321", Telefone = "18988880000", Email = "ana@email.com", Comissao = 4m, Concessionaria = concessionaria, ConcessionariaId = 1 };

            var venda = new Venda
            {
                Carro = carro,
                CarroId = carro.Id,
                Cliente = cliente,
                ClienteId = cliente.Id,
                Vendedor = vendedor,
                VendedorId = vendedor.Id,
                DataVenda = DateTime.Now,
                Valor = 115000m,
                FormaPagamento = "Financiamento"
            };

            var result = new VendaValidator().Validate(venda);
            Assert.IsTrue(result.IsValid);
        }
    }
}
