using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class ProduccionConfiguration : IEntityTypeConfiguration<Produccion>
    {
        public void Configure(EntityTypeBuilder<Produccion> builder)
        {
            builder.ToTable("producciones");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("varchar(150)");

            builder.Property(p => p.Descripcion)
                .HasMaxLength(500)
                .HasColumnType("varchar(500)");

            builder.Property(p => p.FechaInicio)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(p => p.FechaFin)
                .HasColumnType("datetime2");

            builder.HasOne(p => p.UsuarioResponsable)
                .WithMany(u => u.ProduccionesResponsable)
                .HasForeignKey(p => p.UsuarioResponsableId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
