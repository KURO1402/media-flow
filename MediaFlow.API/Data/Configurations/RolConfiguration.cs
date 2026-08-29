using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class RolConfiguration : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            builder.ToTable("roles");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Nombre)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)");

            builder.Property(r => r.Descripcion)
                .HasMaxLength(200)
                .HasColumnType("varchar(200)");

            builder.HasIndex(r => r.Nombre).IsUnique();

            // Datos de inicio (seed data): roles base del sistema.
            // Los Id son fijos porque HasData los necesita explícitos y estables entre migraciones.
            builder.HasData(
                new Rol { Id = 1, Nombre = "Administrador", Descripcion = "Gestiona usuarios, roles y seguridad de la API" },
                new Rol { Id = 2, Nombre = "Productor", Descripcion = "Gestiona producciones, proyectos y planificacion de escenas (Web)" },
                new Rol { Id = 3, Nombre = "TecnicoAV", Descripcion = "Administra equipos, camaras, microfonos, iluminacion y mantenimientos (Windows)" },
                new Rol { Id = 4, Nombre = "EquipoProduccion", Descripcion = "Registra inicio/fin de grabaciones e incidencias en campo (Movil)" }
            );
        }
    }
}
