using DTO;
using Gestores.Interfaces;

namespace Controllers;

public class ControllerGestorRecursos
{
    private readonly IGestorRecursos _gestorRecursos;

    public ControllerGestorRecursos(IGestorRecursos gestor)
    {
        _gestorRecursos = gestor;
    }

    public List<RecursoDTO> ObtenerRecursos()
    {
        return _gestorRecursos.ObtenerRecursos();
    }
    
    public void AgregarRecurso(UsuarioVerificarPermisosDTO usuarioDTO, RecursoDTO recursoDTO)
    {
        _gestorRecursos.AgregarRecurso(usuarioDTO, recursoDTO);
    }
    
    public void EliminarRecurso(UsuarioVerificarPermisosDTO usuarioDTO, string nombre)
    {
        _gestorRecursos.EliminarRecurso(usuarioDTO, nombre);
    }
    
    public void ModificarNombre(UsuarioVerificarPermisosDTO usuarioDTO, string antiguoNombre, string nuevoNombre)
    {
        _gestorRecursos.ModificarNombre(usuarioDTO, antiguoNombre, nuevoNombre);
    }
    
    public void ModificarTipo(UsuarioVerificarPermisosDTO usuarioDTO, string nombre, string nuevoTipo)
    {
        _gestorRecursos.ModificarTipo(usuarioDTO, nombre, nuevoTipo);
    }
    
    public void ModificarDescripcion(UsuarioVerificarPermisosDTO usuarioDTO, string nombre, string nuevaDescripcion)
    {
        _gestorRecursos.ModificarDescripcion(usuarioDTO, nombre, nuevaDescripcion);
    }
    
    public void ModificarCantidad(UsuarioVerificarPermisosDTO usuarioDTO, string nombre, int nuevaCantidad)
    {
        _gestorRecursos.ModificarCantidad(usuarioDTO, nombre, nuevaCantidad);
    }
    
    public List<RecursoResumenDTO> RecursosNoAsignadosATarea(TareaAsignadosDTO tareaDTO)
    {
        return _gestorRecursos.RecursosNoAsignadosATarea(tareaDTO);
    }  
    
    public RecursoDTO ObtenerRecursoDTOPorId(int id)
    {
        return _gestorRecursos.ObtenerRecursoDTOPorId(id);
    }
    
    public void AgregarRecurso(UsuarioVerificarPermisosDTO usuarioDTO, string nombre, string tipo, int cantidad = 1, string? descripcion = null, ProyectoParticipantesDTO? proyectoDTO = null)
    {
        _gestorRecursos.AgregarRecurso(usuarioDTO, nombre, tipo, cantidad, descripcion, proyectoDTO);
    }

}
