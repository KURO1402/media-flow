using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class EscenaConfiguration : IEntityTypeConfiguration<Escena>
    {
        public void Configure(EntityTypeBuilder<Escena> builder)
        {
            builder.ToTable("escenas");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.NumeroEscena)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("varchar(20)");

            builder.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .HasColumnType("varchar(500)");

            builder.Property(e => e.FechaProgramada)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(e => e.Estado)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnType("varchar(20)")
                .HasDefaultValue(EstadoEscena.Programada);

            builder.HasOne(e => e.Proyecto)
                .WithMany(p => p.Escenas)
                .HasForeignKey(e => e.ProyectoId)
                .OnDelete(DeleteBehavior.Cascade); // parte de la cadena Produccion -> Proyecto -> Escena

            builder.HasOne(e => e.Locacion)
                .WithMany(l => l.Escenas)
                .HasForeignKey(e => e.LocacionId)
                .OnDelete(DeleteBehavior.Restrict); // no borrar en cascada una locación usada
        }
    }
}
