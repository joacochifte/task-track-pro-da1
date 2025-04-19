namespace Dominio;

public class AsignacionUsuarioProyecto
{
    public Usuario Usuario { get; set; }
    public Proyecto Proyecto { get; set; }
    public Rol Rol { get; set; }
    
    public AsignacionUsuarioProyecto()
    {
        
    }
    public AsignacionUsuarioProyecto(Usuario usuario, Proyecto proyecto,  Rol rol)
    {
        Usuario = usuario;
        Proyecto = proyecto;
        Rol = rol;
        
        proyecto.AgregarAsignacion(this);
        usuario.AgregarAsignacion(this);
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is AsignacionUsuarioProyecto aup)
        {
            return aup.Usuario == this.Usuario && aup.Proyecto == this.Proyecto && aup.Rol == this.Rol;
        }
        return false;
    }
}