namespace DTO;

public class RecursoDTO
{
    public string Nombre { get; set; }
    public int Id { get; set; }
    public string Tipo { get; set; }
    public string Descripcion { get; set; }
    public int CantidadDisponible { get; set; }
     
    public override bool Equals(object? obj)
    {
        if (obj is not RecursoDTO recurso)
        {
            return false;
        }
        return Nombre == recurso.Nombre;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Nombre);
    }
    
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