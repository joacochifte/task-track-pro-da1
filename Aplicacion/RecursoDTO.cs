namespace Aplicacion;

public class RecursoDTO
{
    public string Nombre { get; set; }
    public int Id { get; set; }
    public string Tipo { get; set; }
    public string Descripcion { get; set; }
    public ProyectoDTO Proyecto { get; set; }
    public int CantidadDisponible { get; set; }
}