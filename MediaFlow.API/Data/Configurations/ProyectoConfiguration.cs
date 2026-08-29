using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class ProyectoConfiguration : IEntityTypeConfiguration<Proyecto>
    {
        public void Configure(EntityTypeBuilder<Proyecto> builder)
        {
            builder.ToTable("proyectos");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("varchar(150)");

            builder.Property(p => p.Descripcion)
                .HasMaxLength(500)
                .HasColumnType("varchar(500)");

            builder.Property(p => p.Estado)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnType("varchar(20)")
                .HasDefaultValue(EstadoProyecto.Planificacion);

            builder.Property(p => p.FechaInicio)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(p => p.FechaFin)
                .HasColumnType("datetime2");

            builder.HasOne(p => p.Produccion)
                .WithMany(pr => pr.Proyectos)
                .HasForeignKey(p => p.ProduccionId)
                .OnDelete(DeleteBehavior.Cascade); // si se borra la producción, se borran sus proyectos
        }
    }
}
