using DataAccess.InterfacesRepositorios;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios.RepositoriosBaseDeDatos;

public class RepositorioTareaDb : IRepositorioTareas
{
    private readonly SqlContext _sql;

    public RepositorioTareaDb(SqlContext sql)
    {
        _sql = sql;
    }

    public IEnumerable<Tarea> ObtenerTodos()
    {
        return _sql.Tareas
            .Include(t => t.Recursos)
            .ThenInclude(rt => rt.Recurso)
            .Include(t => t.Sucesores)
            .ThenInclude(s => s.Tarea)
            .Include(t => t.Dependencias)
            .ThenInclude(d => d.Tarea)
            .Include(t => t.UsuariosAsignados)
            .Include(t => t.Proyecto);
    }

    public Tarea ObtenerPorId(int id)
    {
        return ObtenerTodos().FirstOrDefault(t => t.Id == id)
               ?? throw new ArgumentException($"No existe tarea con id {id}");
    }

    public Tarea Insertar(Tarea entidad)
    {
        var entrada = _sql.Tareas.Add(entidad);
        Guardar();
        return entrada.Entity;
    }

    public void Borrar(int id)
    {
        var tarea = ObtenerPorId(id);
        _sql.Tareas.Remove(tarea);
        Guardar();
    }

    public void Actualizar(Tarea entidad)
    {
        _sql.Tareas.Update(entidad);
        Guardar();
    }

    public void Guardar()
    {
        _sql.SaveChanges();
    }
    
    public void EliminarRelacionSucesor(Sucesor sucesor)
    {
        _sql.Remove(sucesor);
    }

    public void EliminarRelacionDependencia(Dependencia dependencia)
    {
        _sql.Remove(dependencia);
    }
}