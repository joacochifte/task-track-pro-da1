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

    public IEnumerable<Proyecto> ObtenerTodos() => throw new NotImplementedException();
    public Proyecto ObtenerPorId(int id) => throw new NotImplementedException();
    public void Insertar(Proyecto entidad) => throw new NotImplementedException();
    public void Borrar(int id) => throw new NotImplementedException();
    public void Actualizar(Proyecto entidad) => throw new NotImplementedException();
    public void Guardar() => throw new NotImplementedException();
}
