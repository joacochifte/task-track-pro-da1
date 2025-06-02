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

    private IIncludableQueryable<Proyecto, List<Tarea>> IncluirTodosIntermediario()
    {
        return _sql.Proyectos
            .Include(p => p.MiembrosDelProyecto)
            .Include(p => p.Tareas);
    }

    public IEnumerable<Proyecto> ObtenerTodos()
    {
        return IncluirTodosIntermediario();
    }

    public Proyecto ObtenerPorId(int id)
    {
        return IncluirTodosIntermediario().FirstOrDefault(p => p.Id == id)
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
