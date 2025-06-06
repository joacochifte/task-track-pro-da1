using DataAccess;
using DataAccess.InterfacesRepositorios;
using DataAccess.Repositorios;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using Dominio.Excepciones;
using Dominio.InterfacesExportadores;
using Gestores.Interfaces;

namespace Gestores;

public class GestorProyectos : IGestorProyectos
{
    private IRepositorio<Proyecto> _repositorio;
    public List<Proyecto> Proyectos => _repositorio.ObtenerTodos().ToList();

    public GestorProyectos()
    {
        var nombreBd = Guid.NewGuid().ToString("N");
        var opciones = HelperBdEnMemoria.ObtenerContexto(nombreBd);
        _repositorio = new RepositorioProyectoDb(opciones);
    }
    
    public GestorProyectos(IRepositorio<Proyecto> repositorio)
    {
        _repositorio = repositorio;
    }
    
    public void AgregarProyecto(string nombre, string descripcion, DateTime fechaInicio, Usuario usuarioQueIntentaAgregar)
    {   
        ValidarPermisosDeAgregarProyecto(usuarioQueIntentaAgregar);
        Proyecto p = new Proyecto(nombre, descripcion, fechaInicio);
        _repositorio.Insertar(p);
    }
    public void AgregarProyecto(Proyecto p, Usuario usuarioQueIntentaAgregar)
    {
        ValidarPermisosDeAgregarProyecto(usuarioQueIntentaAgregar);
        _repositorio.Insertar(p);
    }
    
    public void EliminarProyecto(Proyecto p, Usuario usuarioQueIntentaEliminar)
    {
        ValidarProyectoPerteneceAListaDeProyectos(p);
        ValidarPermisosDeEliminacionYAsignacion(usuarioQueIntentaEliminar, p);
        _repositorio.Borrar(p.Id);
    }
    public void ModificarFechaInicio(Proyecto p, DateTime nuevaFecha, Usuario usuarioQueIntentaModificar)
    {
        ValidarPermisosDeModificacionDeProyecto(usuarioQueIntentaModificar, p);
        ValidarProyectoPerteneceAListaDeProyectos(p);
        p.FechaInicio = nuevaFecha;
    }
    
    public void ModificarDescripcion(Proyecto p, String nuevaDescripcion, Usuario usuarioQueIntentaModificar)
    {
        ValidarPermisosDeModificacionDeProyecto(usuarioQueIntentaModificar, p);
        ValidarProyectoPerteneceAListaDeProyectos(p);
        p.Descripcion = nuevaDescripcion;
    }

    public void AsignarUsuarioAProyecto(Usuario usuario, Proyecto proyecto, Usuario usuarioQueIntentaModificar)
    {
        ValidarPermisosDeEliminacionYAsignacion(usuarioQueIntentaModificar, proyecto);
        proyecto.AgregarMiembro(usuario);
    }

    public void EliminarUsuarioDeProyecto(Usuario usuarioAEliminar, Proyecto proyecto,
        Usuario usuarioQueIntentaEliminar)
    {
        ValidarMiembroDelProyecto(usuarioAEliminar, proyecto);
        ValidarPermisosDeEliminacionYAsignacion(usuarioQueIntentaEliminar, proyecto);
        
        foreach (var tarea in proyecto.Tareas)
        {
            tarea.UsuariosAsignados.Remove(usuarioAEliminar);
        }
        
        proyecto.MiembrosDelProyecto.Remove(usuarioAEliminar);
        usuarioAEliminar.ProyectosEnLosQueEsMiembro.Remove(proyecto);
    }
    
    public void ModificarAdministradorDeProyecto(Proyecto proyecto, Usuario nuevoAdministradorDeProyecto,
        Usuario administradorDeSistema)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        ValidarPermisosModificacionDeAdministrador(administradorDeSistema);
        proyecto.Administrador = nuevoAdministradorDeProyecto;
    }

    public bool EsAdminDeAlgunProyecto(Usuario usuario)
    {
        return Proyectos.Any(p => p.Administrador.Equals(usuario));
    }
    
    private void ValidarProyectoPerteneceAListaDeProyectos(Proyecto proyecto)
    {
        if (!Proyectos.Contains(proyecto))
        {
            throw new InvalidOperationException("El proyecto no está en la lista.");
        }
    }
    
    private void ValidarPermisosDeAgregarProyecto(Usuario usuario)
    {
        if (!usuario.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solamente los administradores del sistema pueden agregar proyectos");
        }
    }
    
    private void ValidarPermisosDeModificacionDeProyecto(Usuario usuario, Proyecto proyecto)
    {
        if (!EsAdministradorDeProyecto(proyecto, usuario))
        {
            throw new NoAutorizadoException("Solo el administrador del proyecto puede modificar un proyecto.");
        }
    }
    
    private void ValidarMiembroDelProyecto(Usuario usuario, Proyecto proyecto)
    {
        if (!proyecto.MiembrosDelProyecto.Contains(usuario))
        {
            throw new InvalidOperationException("El usuario no es miembro del proyecto.");
        }
    }
    
    private void ValidarPermisosDeEliminacionYAsignacion(Usuario usuario, Proyecto proyecto)
    {
        if (!EsAdministradorDeProyecto(proyecto, usuario) && !usuario.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden eliminar o asignar a un usuario a un proyecto.");
        }
    }
    
    private bool EsAdministradorDeProyecto(Proyecto proyecto, Usuario usuario)
    {
        return usuario.Equals(proyecto.Administrador);
    }
    
    private void ValidarPermisosModificacionDeAdministrador(Usuario usuario)
    {
        if (!usuario.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores de sistema pueden realizar esta acción.");
        }
    }

    public Proyecto ObtenerProyectoPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }
    
    public List<Proyecto> ObtenerProyectosVisibles(Usuario usuario)
    {
        if (usuario.EsAdminSistema)
        {
            return Proyectos;
        }
        var proyectos = usuario.ProyectosEnLosQueEsMiembro.ToList();
        proyectos.AddRange(Proyectos.Where(p => (p.Administrador != null && p.Administrador.Equals(usuario) && !proyectos.Contains(p)) || (p.Lider != null && p.Lider.Equals(usuario) && !proyectos.Contains(p))));
        return proyectos;
    }

    public bool ObtenerDisponibilidadRecurso(Recurso recurso, DateTime fechaInicio, DateTime fechaFin, int cantidad)
    {
        return DisponibilidadTotalRecurso(recurso, fechaInicio, fechaFin) >= cantidad;
    }

    private int DisponibilidadTotalRecurso(Recurso recurso, DateTime fechaInicio, DateTime fechaFin)
    {
        var usoTotalDelRecurso = 0;
        foreach (var proyecto in Proyectos)
        {
            usoTotalDelRecurso += proyecto.UsoTotalDeRecurso(recurso, fechaInicio, fechaFin);
        }
        return recurso.CantidadDisponible - usoTotalDelRecurso;
    }

    public DateTime EncontrarFechaDisponible(Recurso recurso, int cantidadNecesaria, int duracionEnHoras)
    {
        if (recurso.CantidadDisponible < cantidadNecesaria)
        {
            throw new RecursoIndisponibleException(recurso.Nombre);
        }
        
        bool seEncontroFecha = false;
        DateTime fecha = DateTime.Today;
        while (!seEncontroFecha)
        {
            var disponibilidadActual = DisponibilidadTotalRecurso(recurso, fecha, fecha.AddHours(duracionEnHoras));
            if (disponibilidadActual >= cantidadNecesaria)
            {
                seEncontroFecha = true;
            }
            else
            {
                fecha = fecha.AddDays(1);
            }
        }
        
        return fecha;
    }
        
    public string ExportarProyectosLideradosPor(Usuario usuario, IExportadorProyectos exportador)
    {
        var proyectosDelLider = Proyectos
            .Where(p => p.Lider != null && p.Lider.Equals(usuario))
            .ToList();
        
        return exportador.Exportar(proyectosDelLider);
    }   
    
    public List<Proyecto> ProyectosLideradosPor(Usuario usuario)
    {
        return Proyectos
            .Where(p => p.Lider != null && p.Lider.Equals(usuario))
            .ToList();
    }

    public void ModificarLiderDeProyecto(Proyecto proyecto, Usuario nuevoLider, Usuario usuarioQueIntentaModificar)
    {
        ValidarPermisosDeModificacionDeProyecto(usuarioQueIntentaModificar, proyecto);
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        proyecto.Lider = nuevoLider;
    }

    public Dictionary<DateTime, int> DisponibilidadRecursoPorFechas(Recurso recurso, DateTime fechaInicio,
        DateTime fechaFin)
    {
        var dic = new  Dictionary<DateTime, int>();
        for (DateTime fechaActual = fechaInicio; fechaActual <= fechaFin; fechaActual = fechaActual.AddDays(1))
        {
            dic.TryAdd(fechaActual, DisponibilidadTotalRecurso(recurso, fechaActual, fechaActual.AddDays(1)));
        }

        return dic;
    }
}