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
    public void ModificarFechaInicio(Proyecto p, DateTime nuevaFecha, Usuario usuarioQueIntentaModificar)
    {
        if (!EsAdministradorDeProyecto(p, usuarioQueIntentaModificar))
        {
            throw new UnauthorizedAccessException("Solo el administrador puede modificar un proyecto.");
        }
        if (!Proyectos.Contains(p))
        {
            throw new InvalidOperationException("El proyecto no está en la lista.");
        }
        p.FechaInicio = nuevaFecha;
    }
    
    public void ModificarDescripcion(Proyecto p, String nuevaDescripcion, Usuario usuarioQueIntentaModificar)
    {
        if (!EsAdministradorDeProyecto(p, usuarioQueIntentaModificar))
        {
            throw new UnauthorizedAccessException("Solo el administrador puede modificar un proyecto.");
        }
        if (!Proyectos.Contains(p))
        {
            throw new InvalidOperationException("El proyecto no está en la lista.");
        }
        p.Descripcion = nuevaDescripcion;
    }

    public void AsignarUsuarioAProyecto(Usuario usuario, Proyecto proyecto, Usuario usuarioQueIntentaModificar)
    {
        if (!EsAdministradorDeProyecto(proyecto, usuarioQueIntentaModificar) && !usuarioQueIntentaModificar.EsAdminSistema)
        {
            throw new UnauthorizedAccessException("Solo el administrador puede modificar un proyecto.");
        }
        usuario.AsignarAProyecto(proyecto);
        proyecto.AgregarMiembro(usuario);
    }

    public void EliminarUsuarioDeProyecto(Usuario usuarioAEliminar, Proyecto proyecto,
        Usuario usuarioQueIntentaEliminar)
    {
        ValidarMiembroDelProyecto(usuarioAEliminar, proyecto);
        if (!EsAdministradorDeProyecto(proyecto, usuarioQueIntentaEliminar) && !usuarioQueIntentaEliminar.EsAdminSistema)
        {
            throw new UnauthorizedAccessException("Solo el administrador puede eliminar a un miembro del proyecto.");
        }
        proyecto.MiembrosDelProyecto.Remove(usuarioAEliminar);
        usuarioAEliminar.ProyectosEnLosQueEsMiembro.Remove(proyecto);
    }
    
    private bool EsAdministradorDeProyecto(Proyecto proyecto, Usuario usuario)
    {
        return usuario.Equals(proyecto.Administrador);
    }
    
    private void ValidarMiembroDelProyecto(Usuario usuario, Proyecto proyecto)
    {
        if (!proyecto.MiembrosDelProyecto.Contains(usuario))
        {
            throw new ArgumentException("El usuario no es miembro del proyecto.");
        }
    }
}