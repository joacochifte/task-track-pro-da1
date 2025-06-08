namespace DTO;

public class RecursoTareaDTO
{
    public int Id { get; set; }
    public int Cantidad { get; set; } = 1;
    public RecursoDTO Recurso { get; set; }
    
    public TareaDTO Tarea { get; set; }
}