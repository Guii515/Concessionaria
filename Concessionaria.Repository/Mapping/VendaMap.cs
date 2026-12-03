using Concessionaria.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Concessionaria.Repository.Mapping
{
    public class VendaMap : IEntityTypeConfiguration<Venda>
    {
        public void Configure(EntityTypeBuilder<Venda> builder)
        {
            builder.ToTable("Venda");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DataVenda)
                .IsRequired();
            builder.Property(x => x.Valor)
                .HasPrecision(12, 2)
                .IsRequired();
            builder.Property(x => x.FormaPagamento)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasOne(x => x.Carro)
                .WithMany()
                .HasForeignKey(x => x.CarroId)
                .IsRequired();

            builder.HasOne(x => x.Cliente)
                .WithMany(c => c.Vendas)
                .HasForeignKey(x => x.ClienteId)
                .IsRequired();

            builder.HasOne(x => x.Vendedor)
                .WithMany(v => v.Vendas)
                .HasForeignKey(x => x.VendedorId)
                .IsRequired();
        }
    }
}
