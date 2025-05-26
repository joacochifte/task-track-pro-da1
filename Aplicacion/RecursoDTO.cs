namespace Aplicacion;

public class RecursoDTO
{
    public string Nombre { get; set; }
    public int Id { get; set; }
    public string Tipo { get; set; }
    public string Descripcion { get; set; }
    public ProyectoResumenDTO Proyecto { get; set; }
}