using AutoMapper;
using Concessionaria.App.Cadastros;
using Concessionaria.App.Models;
using Concessionaria.Domain;
using Concessionaria.Repository.Base;
using Concessionaria.Repository.Context;
using Concessionaria.Service.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using ConcessionariaEntity = Concessionaria.Domain.Concessionaria;

namespace Concessionaria.App.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services = null!;
        public static IServiceProvider ServiceProvider = null!;

        public static void Configure()
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            Services = new ServiceCollection();

            #region Banco de Dados Injeção de Dependência
            var strCon = File.ReadAllText("Config/ConfigDB.txt");
            Services.AddDbContext<ConcessionariaContext>(options => options.UseNpgsql(strCon));
            #endregion

            #region Repositórios Injeção de Dependência
            Services.AddScoped<IBaseRepository<Marca>, BaseRepository<Marca>>();
            Services.AddScoped<IBaseRepository<ConcessionariaEntity>, BaseRepository<ConcessionariaEntity>>();
            Services.AddScoped<IBaseRepository<Carro>, BaseRepository<Carro>>();
            Services.AddScoped<IBaseRepository<Cliente>, BaseRepository<Cliente>>();
            Services.AddScoped<IBaseRepository<Vendedor>, BaseRepository<Vendedor>>();
            Services.AddScoped<IBaseRepository<Venda>, BaseRepository<Venda>>();
            #endregion

            #region Serviços Injeção de Dependência
            Services.AddScoped<IBaseService<Marca>, BaseService<Marca>>();
            Services.AddScoped<IBaseService<ConcessionariaEntity>, BaseService<ConcessionariaEntity>>();
            Services.AddScoped<IBaseService<Carro>, BaseService<Carro>>();
            Services.AddScoped<IBaseService<Cliente>, BaseService<Cliente>>();
            Services.AddScoped<IBaseService<Vendedor>, BaseService<Vendedor>>();
            Services.AddScoped<IBaseService<Venda>, BaseService<Venda>>();
            #endregion

            #region AutoMapper Injeção de Dependência
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Carro, CarroViewModel>()
                    .ForMember(d => d.NomeMarca, o => o.MapFrom(s => s.Marca != null ? s.Marca.Nome : string.Empty))
                    .ForMember(d => d.NomeConcessionaria, o => o.MapFrom(s => s.Concessionaria != null ? s.Concessionaria.Nome : string.Empty));

                cfg.CreateMap<Vendedor, VendedorViewModel>()
                    .ForMember(d => d.NomeConcessionaria, o => o.MapFrom(s => s.Concessionaria != null ? s.Concessionaria.Nome : string.Empty));

                cfg.CreateMap<Venda, VendaViewModel>()
                    .ForMember(d => d.Carro, o => o.MapFrom(s => s.Carro != null
                        ? $"{(s.Carro.Marca != null ? s.Carro.Marca.Nome + " " : "")}{s.Carro.Modelo} ({s.Carro.Ano})"
                        : string.Empty))
                    .ForMember(d => d.NomeCliente, o => o.MapFrom(s => s.Cliente != null ? s.Cliente.Nome : string.Empty))
                    .ForMember(d => d.NomeVendedor, o => o.MapFrom(s => s.Vendedor != null ? s.Vendedor.Nome : string.Empty));
            }, NullLoggerFactory.Instance);

            Services.AddSingleton(mapperConfig.CreateMapper());
            #endregion

            #region Formulários Injeção de Dependência
            Services.AddTransient<CadastroMarca>();
            Services.AddTransient<CadastroConcessionaria>();
            Services.AddTransient<CadastroCarro>();
            Services.AddTransient<CadastroCliente>();
            Services.AddTransient<CadastroVendedor>();
            Services.AddTransient<CadastroVenda>();
            #endregion

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}
