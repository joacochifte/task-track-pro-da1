using Dominio;
using Microsoft.VisualBasic.CompilerServices;

namespace Gestores.Repositorios;

public class RepositorioEnMemoria<T> where T : EntidadBase
{
    private List<T> _entidades = [];
    
    public IEnumerable<T> ObtenerTodos()
    {
        return _entidades;
    }

    public void Insertar(T entidad)
    {
        if (_entidades.Any(x => x.Id == entidad.Id))
        {
            throw new InvalidOperationException($"Ya existe un registro con el id {entidad.Id}");
            
        }
        _entidades.Add(entidad);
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
        Borrar(entidad.Id);
        Insertar(entidad);
    }
}