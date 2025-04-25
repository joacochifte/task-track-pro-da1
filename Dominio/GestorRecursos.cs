using Dominio.Excepciones;

namespace Dominio;

public class GestorRecursos
{
    public List<Recurso> Recursos { get; } = [];

    public void AgregarRecurso(Usuario usuario, Recurso recurso)
    {
        if (!usuario.EsAdminSistema) throw new NoAutorizadoException("Solo administradores pueden agregar nuevos recursos");
        if (Recursos.Any(r => r.Nombre == recurso.Nombre))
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
        if (!usuario.EsAdminSistema) throw new NoAutorizadoException("Solo administradores pueden eliminar recursos");
        var recurso = Recursos.First(r => r.Nombre == nombre);
        if (recurso.EnUso()) throw new RecursoEnUsoException();
        Recursos.RemoveAll(r => r.Nombre == nombre);
    }
}