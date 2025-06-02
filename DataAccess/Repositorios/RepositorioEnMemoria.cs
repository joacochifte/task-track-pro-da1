using DataAccess.InterfacesRepositorios;
using Dominio;

namespace DataAccess.Repositorios;

public class RepositorioEnMemoria<T> : IRepositorio<T> where T : EntidadBase
{
    private readonly List<T> _entidades = [];
    
    public IEnumerable<T> ObtenerTodos()
    {
        return _entidades;
    }

    public T Insertar(T entidad)
    {
        if (_entidades.Any(x => x.Id == entidad.Id))
        {
            throw new InvalidOperationException($"Ya existe un registro con el id {entidad.Id}");
            
        }
        _entidades.Add(entidad);

        return entidad;
    }

    public T ObtenerPorId(int id)
    {
        return _entidades.FirstOrDefault(item => item.Id == id) ?? throw new ArgumentException($"No existe una entidad asociada con el id {id}");
    }

    public void Borrar(int id)
    {
        _entidades.RemoveAll(t => t.Id == id);
    }

    public void Actualizar(T entidad)
    {
        if (_entidades.All(x => x.Id != entidad.Id))
        {
            throw new InvalidOperationException("No se puede actualizar un registro que no existe");
        }
        Borrar(entidad.Id);
        Insertar(entidad);
    }

    public void Guardar()
    {
        throw new NotImplementedException();
    }
}