namespace Dominio.InterfacesRepositorios;

public interface IRepositorioUsuario<T>
{
    IEnumerable<T> ObtenerTodos();
    T ObtenerPorId(int id);
    void Insertar(T entidad);
    void Borrar(int id);
    void Actualizar(T entidad);
    void Guardar();
}