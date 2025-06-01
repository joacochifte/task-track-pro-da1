namespace Dominio;

public class RecursoTarea
{
    public int Cantidad { get; set; } = 1;
    public Recurso Recurso { get; set; }
    
    public Tarea Tarea { get; set; }
}