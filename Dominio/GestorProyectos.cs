namespace Dominio;

public class GestorProyectos
{
    public List<Proyecto> Proyectos { get; set; } = [];
    
    public void AgregarProyecto(string nombre, string descripcion, DateTime fechaInicio)
    {
        Proyecto p = new Proyecto(nombre, descripcion, fechaInicio);
        Proyectos.Add(p);
    }
    
    public void EliminarProyecto(Proyecto p)
    {
        Proyectos.Remove(p);
    }
    public void ModificarFechaInicio(Proyecto p, DateTime nuevaFecha)
    {
        if (!Proyectos.Contains(p))
        {
            throw new InvalidOperationException("El proyecto no está en la lista.");
        }
        p.FechaInicio = nuevaFecha;
    }
    
    public void ModificarDescripcion(Proyecto p, String nuevaDescripcion)
    {
        if (!Proyectos.Contains(p))
        {
            throw new InvalidOperationException("El proyecto no está en la lista.");
        }
        p.Descripcion = nuevaDescripcion;
    }

    public void AsignarUsuarioAProyecto(Usuario usuario, Proyecto proyecto, Rol rol)
    {
        AsignacionUsuarioProyecto asignacion = new AsignacionUsuarioProyecto(usuario, proyecto, rol);
    }
}