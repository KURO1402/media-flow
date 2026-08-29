using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class EquipoConfiguration : IEntityTypeConfiguration<Equipo>
    {
        public void Configure(EntityTypeBuilder<Equipo> builder)
        {
            builder.ToTable("equipos");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(120)
                .HasColumnType("varchar(120)");

            builder.Property(e => e.Tipo)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnType("varchar(20)");

            builder.Property(e => e.Marca)
                .HasMaxLength(80)
                .HasColumnType("varchar(80)");

            builder.Property(e => e.Modelo)
                .HasMaxLength(80)
                .HasColumnType("varchar(80)");

            builder.Property(e => e.NumeroSerie)
                .HasMaxLength(80)
                .HasColumnType("varchar(80)");

            builder.Property(e => e.Estado)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnType("varchar(20)")
                .HasDefaultValue(EstadoEquipo.Disponible);

            builder.Property(e => e.FechaAdquisicion)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.HasIndex(e => e.NumeroSerie).IsUnique();
        }
    }
}
