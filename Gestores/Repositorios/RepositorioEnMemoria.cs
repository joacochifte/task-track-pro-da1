namespace Gestores.Repositorios;

public class RepositorioEnMemoria<T>
{
    public IEnumerable<T> ObtenerTodos()
    {
        return [];
    }
}