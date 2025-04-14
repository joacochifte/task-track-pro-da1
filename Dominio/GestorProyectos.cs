namespace Dominio;

public class GestorProyectos
{
    public List<Proyecto> ListaProyectos { get; set; } = [];
    
    public void AgregarProyecto(string nombre, string descripcion, DateTime fechaInicio)
    {
        Proyecto p = new Proyecto(nombre, descripcion, fechaInicio);
        ListaProyectos.Add(p);
    }
    
    public void EliminarProyecto(Proyecto p)
    {
        ListaProyectos.Remove(p);
    }
    public void ModificarFechaInicio(Proyecto p, DateTime nuevaFecha)
    {
        p.FechaInicio = nuevaFecha;
    }
}