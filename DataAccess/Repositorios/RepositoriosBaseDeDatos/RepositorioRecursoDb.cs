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
        return _sql.Recursos.FirstOrDefault(r => r.Id == id)
               ?? throw new ArgumentException($"No existe un recurso con id {id}");
    }

    public Recurso Insertar(Recurso entidad)
    {
        var entrada = _sql.Recursos.Add(entidad);
        Guardar();

        return entrada.Entity;
    }

    public void Borrar(int id)
    {
        throw new NotImplementedException();
    }

    public void Actualizar(Recurso entidad)
    {
        _sql.Recursos.Update(entidad);
        Guardar();
    }

    public void Guardar()
    {
        _sql.SaveChanges();
    }
}