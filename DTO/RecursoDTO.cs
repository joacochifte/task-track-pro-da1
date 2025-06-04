namespace DTO;

public class RecursoDTO
{
    public string Nombre { get; set; }
    public int Id { get; set; }
    public string Tipo { get; set; }
    public string Descripcion { get; set; }
    public ProyectoDTO Proyecto { get; set; }
    public int CantidadDisponible { get; set; }
    
    public static explicit operator RecursoCantidadDisponibleDTO(RecursoDTO recursoDto)
    {
        return new RecursoCantidadDisponibleDTO
        {
            Id = recursoDto.Id,
            Nombre =  recursoDto.Nombre,
            CantidadDisponible = recursoDto.CantidadDisponible,
        };
    }
}