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

    public Proyecto ObtenerPorId(int id) => throw new NotImplementedException();
    public void Insertar(Proyecto entidad)
    {
        _sql.Proyectos.Add(entidad);
    }
    
    public void Borrar(int id) => throw new NotImplementedException();
    public void Actualizar(Proyecto entidad) => throw new NotImplementedException();
    public void Guardar()
    {
        _sql.SaveChanges();
    }

}
