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
        throw new NotImplementedException();
    }

    public Tarea ObtenerPorId(int id)
    {
        throw new NotImplementedException();
    }

    public Tarea Insertar(Tarea entidad)
    {
        throw new NotImplementedException();
    }

    public void Borrar(int id)
    {
        throw new NotImplementedException();
    }

    public void Actualizar(Tarea entidad)
    {
        throw new NotImplementedException();
    }

    public void Guardar()
    {
        throw new NotImplementedException();
    }
}