using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class GrabacionConfiguration : IEntityTypeConfiguration<Grabacion>
    {
        public void Configure(EntityTypeBuilder<Grabacion> builder)
        {
            builder.ToTable("grabaciones");
            builder.HasKey(g => g.Id);

            builder.Property(g => g.FechaHoraInicio)
                .HasColumnType("datetime2");

            builder.Property(g => g.FechaHoraFin)
                .HasColumnType("datetime2");

            builder.Property(g => g.Estado)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnType("varchar(20)")
                .HasDefaultValue(EstadoGrabacion.Pendiente);

            builder.Property(g => g.Observaciones)
                .HasMaxLength(500)
                .HasColumnType("varchar(500)");

            builder.HasOne(g => g.Escena)
                .WithMany(e => e.Grabaciones)
                .HasForeignKey(g => g.EscenaId)
                .OnDelete(DeleteBehavior.Cascade); // sigue la cadena Produccion -> Proyecto -> Escena -> Grabacion

            builder.HasOne(g => g.Usuario)
                .WithMany(u => u.Grabaciones)
                .HasForeignKey(g => g.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
