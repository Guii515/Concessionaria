using ConcessionariaEntity = Concessionaria.Domain.Concessionaria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Concessionaria.Repository.Mapping
{
    public class ConcessionariaMap : IEntityTypeConfiguration<ConcessionariaEntity>
    {
        public void Configure(EntityTypeBuilder<ConcessionariaEntity> builder)
        {
            builder.ToTable("Concessionaria");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.CNPJ)
                .IsRequired()
                .HasMaxLength(18);
            builder.Property(x => x.Endereco)
                .IsRequired()
                .HasMaxLength(150);
        }
    }
}
