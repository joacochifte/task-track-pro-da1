using DataAccess.InterfacesRepositorios;
using Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace DataAccess.Repositorios.RepositoriosBaseDeDatos;

public class RepositorioUsuarioDb : IRepositorio<Usuario>
{
    private SqlContext _sql;
    
    public RepositorioUsuarioDb(SqlContext sql)
    {
        _sql = sql;
    }

    public IEnumerable<Usuario> ObtenerTodos()
    {
        return ObtenerTodosIntermediario();
    }

    private IIncludableQueryable<Usuario, List<Proyecto>> ObtenerTodosIntermediario()
    {
        return _sql
            .Usuarios
            .Include(u => u.TareasAsignadas)
            .Include(u => u.Alertas)
            .Include(u => u.ProyectosEnLosQueEsMiembro);
    }

    public Usuario ObtenerPorId(int id)
    {
        return ObtenerTodosIntermediario()
            .FirstOrDefault(u => u.Id == id) ??
               throw new ArgumentException($"No existe usuario con id {id}");
    }

    public Usuario Insertar(Usuario entidad)
    {
        var entrada = _sql.Usuarios.Add(entidad);
        Guardar();

        return entrada.Entity;
    }

    public void Borrar(int id)
    {
        var usuario = ObtenerPorId(id);
        _sql.Usuarios.Remove(usuario);
        Guardar();
    }

    public void Actualizar(Usuario entidad)
    {
        _sql.Usuarios.Update(entidad);
        Guardar();
    }

    public void Guardar()
    {
        _sql.SaveChanges();
    }
}