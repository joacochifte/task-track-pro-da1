using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class SqlContext : DbContext
{
    public DbSet<Alerta> Alerta { get; set; }
    public DbSet<Dependencia> Dependencia { get; set; }
    public DbSet<EntidadBase> EntidadBase { get; set; }
    public DbSet<Proyecto> Proyectos { get; set; }
    public DbSet<Recurso> Recursos { get; set; }
    public DbSet<Sucesor> Sucesor { get; set; }
    public DbSet<Tarea> Tareas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    
    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.ProyectosEnLosQueEsMiembro)
            .WithMany(p => p.MiembrosDelProyecto);

        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.TareasAsignadas)
            .WithMany(t => t.UsuariosAsignados);
    }

    private void ConfigurarUsuario(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.ProyectosEnLosQueEsMiembro)
            .WithMany(p => p.MiembrosDelProyecto);

        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.TareasAsignadas)
            .WithMany(t => t.UsuariosAsignados);
    }
}