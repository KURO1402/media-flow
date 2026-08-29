using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Models;

namespace MediaFlow.API.Data
{
    public class MediaFlowDbContext : DbContext
    {
        public MediaFlowDbContext(DbContextOptions<MediaFlowDbContext> options) : base(options) { }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Produccion> Producciones { get; set; }
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Locacion> Locaciones { get; set; }
        public DbSet<Escena> Escenas { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Mantenimiento> Mantenimientos { get; set; }
        public DbSet<AsignacionEquipo> AsignacionEquipos { get; set; }
        public DbSet<Grabacion> Grabaciones { get; set; }
        public DbSet<Incidencia> Incidencias { get; set; }
        public DbSet<MaterialAudiovisual> MaterialesAudiovisuales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MediaFlowDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}