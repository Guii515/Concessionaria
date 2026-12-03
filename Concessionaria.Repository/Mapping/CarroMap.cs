using Concessionaria.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Concessionaria.Repository.Mapping
{
    public class CarroMap : IEntityTypeConfiguration<Carro>
    {
        public void Configure(EntityTypeBuilder<Carro> builder)
        {
            builder.ToTable("Carro");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Modelo)
                .IsRequired()
                .HasMaxLength(80);
            builder.Property(x => x.Ano)
                .IsRequired();
            builder.Property(x => x.Cor)
                .IsRequired()
                .HasMaxLength(40);
            builder.Property(x => x.Preco)
                .HasPrecision(12, 2)
                .IsRequired();
            builder.Property(x => x.Disponivel)
                .HasDefaultValue(true);

            builder.HasOne(x => x.Marca)
                .WithMany(m => m.Carros)
                .HasForeignKey(x => x.MarcaId)
                .IsRequired();

            builder.HasOne(x => x.Concessionaria)
                .WithMany(c => c.Carros)
                .HasForeignKey(x => x.ConcessionariaId)
                .IsRequired();
        }
    }
}
