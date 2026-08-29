using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class MantenimientoConfiguration : IEntityTypeConfiguration<Mantenimiento>
    {
        public void Configure(EntityTypeBuilder<Mantenimiento> builder)
        {
            builder.ToTable("mantenimientos");
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Descripcion)
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("varchar(500)");

            builder.Property(m => m.Costo)
                .HasColumnType("decimal(10,2)");

            builder.Property(m => m.FechaMantenimiento)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(m => m.ProximoMantenimiento)
                .HasColumnType("datetime2");

            builder.HasOne(m => m.Equipo)
                .WithMany(e => e.Mantenimientos)
                .HasForeignKey(m => m.EquipoId)
                .OnDelete(DeleteBehavior.Cascade); // se borran mantenimientos si se borra el equipo

            builder.HasOne(m => m.TecnicoResponsable)
                .WithMany(u => u.MantenimientosRealizados)
                .HasForeignKey(m => m.TecnicoResponsableId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false); // FK opcional
        }
    }
}
