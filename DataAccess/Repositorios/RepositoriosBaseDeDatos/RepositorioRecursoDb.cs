using DataAccess.InterfacesRepositorios;
using Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace DataAccess.Repositorios.RepositoriosBaseDeDatos;

public class RepositorioRecursoDb : IRepositorio<Recurso>
{
    private SqlContext _sql;
    public RepositorioRecursoDb(SqlContext sql)
    {
        _sql = sql;
    }

    public IEnumerable<Recurso> ObtenerTodos()
    {
        throw new NotImplementedException();
    }

    public Recurso ObtenerPorId(int id)
    {
        throw new NotImplementedException();
    }

    public Recurso Insertar(Recurso entidad)
    {
        throw new NotImplementedException();
    }

    public void Borrar(int id)
    {
        throw new NotImplementedException();
    }

    public void Actualizar(Recurso entidad)
    {
        throw new NotImplementedException();
    }

    public void Guardar()
    {
        throw new NotImplementedException();
    }
}