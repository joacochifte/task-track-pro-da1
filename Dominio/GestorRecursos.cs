namespace Dominio;

public class GestorRecursos
{
    public List<Recurso> Recursos { get; } = [];

    public void AgregarRecurso(Recurso recurso)
    {
        Recursos.Add(recurso);
    }
}