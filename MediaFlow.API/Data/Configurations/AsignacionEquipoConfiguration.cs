using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class AsignacionEquipoConfiguration : IEntityTypeConfiguration<AsignacionEquipo>
    {
        public void Configure(EntityTypeBuilder<AsignacionEquipo> builder)
        {
            builder.ToTable("asignacion_equipos");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.FechaAsignacion)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(a => a.FechaDevolucion)
                .HasColumnType("datetime2");

            builder.Property(a => a.Observaciones)
                .HasMaxLength(300)
                .HasColumnType("varchar(300)");

            builder.HasOne(a => a.Escena)
                .WithMany(e => e.AsignacionesEquipos)
                .HasForeignKey(a => a.EscenaId)
                .OnDelete(DeleteBehavior.Restrict); // evita rutas de cascada cruzadas con Equipo

            builder.HasOne(a => a.Equipo)
                .WithMany(e => e.AsignacionesEquipos)
                .HasForeignKey(a => a.EquipoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
