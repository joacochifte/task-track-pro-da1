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
    public DbSet<RecursoTarea> RecursoTareas { get; set; }
    
    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        ConfigurarUsuario(modelBuilder);
        ConfigurarProyecto(modelBuilder);
        ConfigurarDependencia(modelBuilder);
        ConfigurarSucesor(modelBuilder);
        ConfigurarTarea(modelBuilder);
        ConfigurarRecursoTareas(modelBuilder);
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

    private void ConfigurarProyecto(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Proyecto>()
            .HasOne(p => p.Administrador)
            .WithMany()
            .HasForeignKey("AdminId");
        
        modelBuilder.Entity<Proyecto>()
            .HasOne(p => p.Lider)
            .WithMany()
            .HasForeignKey("LiderId")
            .IsRequired(false);
    }

    private void ConfigurarTarea(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tarea>()
            .HasOne(t => t.Proyecto)
            .WithMany(p => p.Tareas);

        modelBuilder.Entity<Tarea>()
            .HasMany(t => t.UsuariosAsignados)
            .WithMany(u => u.TareasAsignadas);
    }

    private void ConfigurarSucesor(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sucesor>()
            .HasOne(s => s.Tarea)
            .WithMany(t => t.Sucesores);
    }

    private void ConfigurarDependencia(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dependencia>()
            .HasOne(d => d.Tarea)
            .WithMany(t => t.Dependencias);
    }

    private void ConfigurarRecursoTareas(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RecursoTarea>()
            .HasOne(rt => rt.Tarea)
            .WithMany(t => t.Recursos)
            .HasForeignKey("TareaId");
        
        modelBuilder.Entity<RecursoTarea>()
            .HasOne(rt => rt.Recurso)
            .WithMany()
            .HasForeignKey("RecursoId");
    }
}