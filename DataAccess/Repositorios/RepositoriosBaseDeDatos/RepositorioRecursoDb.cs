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
    
    private IQueryable<Recurso> ObtenerTodosIntermediario()
    {
        return _sql.Recursos; ;
    }

    public IEnumerable<Recurso> ObtenerTodos()
    {
        return ObtenerTodosIntermediario().ToList();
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
        var recurso = ObtenerPorId(id);
        _sql.Recursos.Remove(recurso);
        Guardar();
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