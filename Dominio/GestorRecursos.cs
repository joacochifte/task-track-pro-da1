using Dominio.Excepciones;

namespace Dominio;

public class GestorRecursos
{
    public List<Recurso> Recursos { get; } = [];

    public void AgregarRecurso(Recurso recurso)
    {
        if (Recursos.Any(r => r.Nombre == recurso.Nombre))
        {
            throw new RecursoYaExisteException(recurso.Nombre);
        }
        Recursos.Add(recurso);
    }
}