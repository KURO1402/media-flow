using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class LocacionConfiguration : IEntityTypeConfiguration<Locacion>
    {
        public void Configure(EntityTypeBuilder<Locacion> builder)
        {
            builder.ToTable("locaciones");
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Nombre)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("varchar(150)");

            builder.Property(l => l.Direccion)
                .IsRequired()
                .HasMaxLength(250)
                .HasColumnType("varchar(250)");

            builder.Property(l => l.Ciudad)
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            builder.Property(l => l.Contacto)
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            builder.Property(l => l.TelefonoContacto)
                .HasMaxLength(20)
                .HasColumnType("varchar(20)");
        }
    }
}
