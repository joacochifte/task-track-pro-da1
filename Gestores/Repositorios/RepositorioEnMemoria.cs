namespace Gestores.Repositorios;

public class RepositorioEnMemoria<T>
{
    private List<T> _entidades = [];
    
    public IEnumerable<T> ObtenerTodos()
    {
        return _entidades;
    }

    public void Insertar(T entidad)
    {
        _entidades.Add(entidad);
    }
}