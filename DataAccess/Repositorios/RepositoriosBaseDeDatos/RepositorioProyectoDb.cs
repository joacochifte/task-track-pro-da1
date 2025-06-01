using DataAccess.InterfacesRepositorios;
using Dominio;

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
        return _sql.Proyectos.ToList();
    }

    public Proyecto ObtenerPorId(int id)
    {
        return _sql.Proyectos.FirstOrDefault(p => p.Id == id)
               ?? throw new ArgumentException($"No existe proyecto con id {id}");
    }

    public void Insertar(Proyecto entidad)
    {
        _sql.Proyectos.Add(entidad);
    }
    
    public void Borrar(int id)
    {
        var proyecto = ObtenerPorId(id);
        _sql.Proyectos.Remove(proyecto);
    }

    public void Actualizar(Proyecto entidad)
    {
        _sql.Proyectos.Update(entidad);
    }

    public void Guardar()
    {
        _sql.SaveChanges();
    }

}
