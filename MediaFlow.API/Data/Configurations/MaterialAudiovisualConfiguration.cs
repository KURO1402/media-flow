using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data.Configurations
{
    public class MaterialAudiovisualConfiguration : IEntityTypeConfiguration<MaterialAudiovisual>
    {
        public void Configure(EntityTypeBuilder<MaterialAudiovisual> builder)
        {
            builder.ToTable("material_audiovisual");
            builder.HasKey(m => m.Id);

            builder.Property(m => m.TipoArchivo)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnType("varchar(20)");

            builder.Property(m => m.NombreArchivo)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("varchar(200)");

            builder.Property(m => m.RutaArchivo)
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("varchar(500)");

            builder.Property(m => m.TamanioMB)
                .HasColumnType("decimal(10,2)");

            builder.Property(m => m.Duracion)
                .HasColumnType("time");

            builder.Property(m => m.FechaCarga)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(m => m.Grabacion)
                .WithMany(g => g.MaterialesAudiovisuales)
                .HasForeignKey(m => m.GrabacionId)
                .OnDelete(DeleteBehavior.Cascade); // sigue la cadena hasta Grabacion
        }
    }
}
