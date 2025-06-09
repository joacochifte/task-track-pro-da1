using DataAccess.InterfacesRepositorios;
using Dominio;

namespace DataAccess.Repositorios.RepositoriosBaseDeDatos;

public class RepositorioTareaDb : IRepositorio<Tarea>
{
    private readonly SqlContext _sql;

    public RepositorioTareaDb(SqlContext sql)
    {
        _sql = sql;
    }

    public IEnumerable<Tarea> ObtenerTodos()
    {
        return _sql.Tareas;
    }

    public Tarea ObtenerPorId(int id)
    {
        return ObtenerTodos().FirstOrDefault(t => t.Id == id)
            ?? throw new ArgumentException($"No existe tarea con id {id}");
    }

    public Tarea Insertar(Tarea entidad)
    {
        var entrada = _sql.Tareas.Add(entidad);
        return entrada.Entity;
    }

    public void Borrar(int id)
    {
        var tarea = ObtenerPorId(id);
        _sql.Tareas.Remove(tarea);
    }

    public void Actualizar(Tarea entidad)
    {
        _sql.Tareas.Update(entidad);
    }

    public void Guardar()
    {
        _sql.SaveChanges();
    }
}