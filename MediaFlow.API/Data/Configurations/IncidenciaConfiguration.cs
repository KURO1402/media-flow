using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class IncidenciaConfiguration : IEntityTypeConfiguration<Incidencia>
    {
        public void Configure(EntityTypeBuilder<Incidencia> builder)
        {
            builder.ToTable("incidencias");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Tipo)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnType("varchar(20)");

            builder.Property(i => i.Gravedad)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnType("varchar(20)")
                .HasDefaultValue(GravedadIncidencia.Media);

            builder.Property(i => i.Descripcion)
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("varchar(500)");

            builder.Property(i => i.FechaReporte)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(i => i.Resuelta)
                .HasDefaultValue(false);

            builder.HasOne(i => i.Grabacion)
                .WithMany(g => g.Incidencias)
                .HasForeignKey(i => i.GrabacionId)
                .OnDelete(DeleteBehavior.Cascade); // sigue la cadena hasta Grabacion

            builder.HasOne(i => i.UsuarioReporta)
                .WithMany(u => u.IncidenciasReportadas)
                .HasForeignKey(i => i.UsuarioReportaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
