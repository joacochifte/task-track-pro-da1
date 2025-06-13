namespace Dominio;

public class RecursoTarea
{
    public int Id { get; set; }
    public int Cantidad { get; set; } = 1;
    public Recurso Recurso { get; init; }
    
    public Tarea Tarea { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is RecursoTarea rt)
        {
            return rt.Recurso.Equals(Recurso);
        }

        return false;
    }

    public override int GetHashCode()
    {
        return Recurso.GetHashCode();
    }
}