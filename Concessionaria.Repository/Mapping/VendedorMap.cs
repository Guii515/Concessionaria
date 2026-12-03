using Concessionaria.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Concessionaria.Repository.Mapping
{
    public class VendedorMap : IEntityTypeConfiguration<Vendedor>
    {
        public void Configure(EntityTypeBuilder<Vendedor> builder)
        {
            builder.ToTable("Vendedor");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.CPF)
                .IsRequired()
                .HasMaxLength(14);
            builder.Property(x => x.Telefone)
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.Comissao)
                .HasPrecision(5, 2)
                .IsRequired();

            builder.HasOne(x => x.Concessionaria)
                .WithMany(c => c.Vendedores)
                .HasForeignKey(x => x.ConcessionariaId)
                .IsRequired();
        }
    }
}
