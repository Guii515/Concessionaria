using Concessionaria.Domain;
using Concessionaria.Repository.Mapping;
using Microsoft.EntityFrameworkCore;
using ConcessionariaEntity = Concessionaria.Domain.Concessionaria;

namespace Concessionaria.Repository.Context
{
    public class ConcessionariaContext : DbContext
    {
        public DbSet<Marca> Marcas { get; set; }
        public DbSet<ConcessionariaEntity> Concessionarias { get; set; }
        public DbSet<Carro> Carros { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Vendedor> Vendedores { get; set; }
        public DbSet<Venda> Vendas { get; set; }

        public ConcessionariaContext(DbContextOptions<ConcessionariaContext> options)
            : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Marca>(new MarcaMap().Configure);
            modelBuilder.Entity<ConcessionariaEntity>(new ConcessionariaMap().Configure);
            modelBuilder.Entity<Carro>(new CarroMap().Configure);
            modelBuilder.Entity<Cliente>(new ClienteMap().Configure);
            modelBuilder.Entity<Vendedor>(new VendedorMap().Configure);
            modelBuilder.Entity<Venda>(new VendaMap().Configure);
        }
    }
}
