using DataAccess.InterfacesRepositorios;
using Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace DataAccess.Repositorios.RepositoriosBaseDeDatos;

public class RepositorioProyectoDb : IRepositorio<Proyecto>
{
    private readonly SqlContext _sql;

    public RepositorioProyectoDb(SqlContext sql)
    {
        _sql = sql;
    }

    public IEnumerable<Proyecto> ObtenerTodos()
    {
        return _sql.Proyectos
            .Include(p => p.Administrador)
            .Include(p => p.Lider)
            .Include(p => p.MiembrosDelProyecto)
            .Include(p => p.Tareas)
            .ThenInclude(t => t.Dependencias)
            .Include(p => p.Tareas)
            .ThenInclude(t => t.Sucesores)
            .Include(p => p.Tareas)
            .ThenInclude(t => t.Recursos)
            .ThenInclude(rt => rt.Recurso);
    }

    public Proyecto ObtenerPorId(int id)
    {
        return ObtenerTodos().FirstOrDefault(p => p.Id == id)
               ?? throw new ArgumentException($"No existe proyecto con id {id}");
    }

    public Proyecto Insertar(Proyecto entidad)
    {
        var proyectoEntrada = _sql.Proyectos.Add(entidad);
        Guardar();

        return proyectoEntrada.Entity;
    }
    
    public void Borrar(int id)
    {
        var proyecto = ObtenerPorId(id);
        _sql.Proyectos.Remove(proyecto);
        Guardar();
    }

    public void Actualizar(Proyecto entidad)
    {
        _sql.Proyectos.Update(entidad);
        Guardar();
    }

    public void Guardar()
    {
        _sql.SaveChanges();
    }

}
