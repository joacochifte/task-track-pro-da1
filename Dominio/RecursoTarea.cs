namespace Dominio;

public class RecursoTarea
{
    public int Id { get; set; }
    public int Cantidad { get; set; } = 1;
    public Recurso Recurso { get; set; }
    
    public Tarea Tarea { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is RecursoTarea rt)
        {
            return rt.Recurso.Equals(this.Recurso);
        }

        return false;
    }

    protected bool Equals(RecursoTarea other)
    {
        return Recurso.Equals(other.Recurso);
    }

    public override int GetHashCode()
    {
        return Recurso.GetHashCode();
    }
}