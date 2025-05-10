using Dominio;
using Dominio.Excepciones;

namespace Gestores;

public class GestorRecursos
{
    public List<Recurso> Recursos { get; } = [];

    public void AgregarRecurso(Usuario usuario, Recurso recurso)
    {
        if (!usuario.EsAdminSistema) throw new NoAutorizadoException("Solo administradores pueden agregar nuevos recursos");
        if (Recursos.Contains(recurso))
        {
            throw new RecursoYaExisteException(recurso.Nombre);
        }
        Recursos.Add(recurso);
    }

    public void AgregarRecurso(Usuario usuario, string nombre, string tipo, string? descripcion = null)
    {
        if (!usuario.EsAdminSistema) throw new NoAutorizadoException("Solo administradores pueden agregar nuevos recursos");
        if (Recursos.Any(r => r.Nombre == nombre))
        {
            throw new RecursoYaExisteException(nombre);
        }
        var recurso = new Recurso();
        recurso.Nombre = nombre;
        recurso.Tipo = tipo;
        if (!string.IsNullOrEmpty(descripcion))
        {
            recurso.Descripcion = descripcion;
        }
        Recursos.Add(recurso);
    }

    public void EliminarRecurso(Usuario usuario, string nombre)
    {
        var recurso = Recursos.FirstOrDefault(r => r.Nombre == nombre) ??
                      throw new ArgumentException($"No existe ningún recurso con nombre {nombre}");
        var estaAutorizado = EstaAutorizado(usuario, recurso);

        if (!estaAutorizado) throw new NoAutorizadoException("Solo los administradores pueden eliminar recursos");
        if (recurso.EnUso()) throw new RecursoEnUsoException();
        Recursos.RemoveAll(r => r.Nombre == nombre);
    }

    private static bool EstaAutorizado(Usuario usuario, Recurso recurso)
    {
        if (usuario.EsAdminSistema) return true;
        if (!recurso.EsExclusivo()) return false;
        var proy = recurso.ObtenerProyectoExclusivo();
        if (proy != null)
        {
            if (proy.Administrador.Equals(usuario)) return true;
        }

        return false;
    }

    public void ModificarNombre(Usuario usuario, string antiguoNombre, string nuevoNombre)
    {
        var recurso = Recursos.FirstOrDefault(r => r.Nombre == antiguoNombre) ??
                      throw new ArgumentException($"No existe un recurso con el nombre {nuevoNombre}");
        if (!EstaAutorizado(usuario, recurso))
            throw new NoAutorizadoException("Solo los administradores pueden modificar recursos");
        recurso.Nombre = nuevoNombre;
    }

    public void ModificarTipo(Usuario usuario, string nombre, string nuevoTipo)
    {
        var recurso = Recursos.FirstOrDefault(r => r.Nombre == nombre) ?? throw new ArgumentException(
            $"No existe un recurso con el nombre {nombre}");
        if (!EstaAutorizado(usuario, recurso)) throw new NoAutorizadoException("Solo administradores pueden modificar recursos");
        recurso.Tipo = nuevoTipo;
    }

    public void ModificarDescripcion(Usuario usuario, string nombre, string nuevaDescripcion)
    {
        var recurso = Recursos.FirstOrDefault(r => r.Nombre == nombre) ??
                      throw new ArgumentException($"No existe un recurso con el nombre {nombre}");
        if (!EstaAutorizado(usuario, recurso))
            throw new NoAutorizadoException("Solo los administradores pueden modificar recursos");
        recurso.Descripcion = nuevaDescripcion;
    }
      
    public Recurso ObtenerRecursoPorId(int id)
    {
        return Recursos.FirstOrDefault(r => r.Id == id) ?? throw new ArgumentException($"No existe un recurso asociado con el id {id}");
    }

    public List<Recurso> RecursosNoAsignadosATarea(Tarea tarea)
    {
        return Recursos.Where(r => !tarea.Recursos.Any(par => par.Key.Equals(r))).ToList();
    }
}