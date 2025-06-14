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
    
    public void AgregarRecurso(UsuarioVerificarPermisosDTO usuarioDto, RecursoDTO recursoDto)
    {
        _gestorRecursos.AgregarRecurso(usuarioDto, recursoDto);
    }
    
    public void EliminarRecurso(UsuarioVerificarPermisosDTO usuarioDto, string nombre)
    {
        _gestorRecursos.EliminarRecurso(usuarioDto, nombre);
    }
    
    public void ModificarNombre(UsuarioVerificarPermisosDTO usuarioDto, string antiguoNombre, string nuevoNombre)
    {
        _gestorRecursos.ModificarNombre(usuarioDto, antiguoNombre, nuevoNombre);
    }
    
    public void ModificarTipo(UsuarioVerificarPermisosDTO usuarioDto, string nombre, string nuevoTipo)
    {
        _gestorRecursos.ModificarTipo(usuarioDto, nombre, nuevoTipo);
    }
    
    public void ModificarDescripcion(UsuarioVerificarPermisosDTO usuarioDto, string nombre, string nuevaDescripcion)
    {
        _gestorRecursos.ModificarDescripcion(usuarioDto, nombre, nuevaDescripcion);
    }
    
    public void ModificarCantidad(UsuarioVerificarPermisosDTO usuarioDto, string nombre, int nuevaCantidad)
    {
        _gestorRecursos.ModificarCantidad(usuarioDto, nombre, nuevaCantidad);
    }
    
    public List<RecursoResumenDTO> RecursosNoAsignadosATarea(TareaAsignadosDTO tareaDto)
    {
        return _gestorRecursos.RecursosNoAsignadosATarea(tareaDto);
    }  
    
    public RecursoDTO ObtenerRecursoDtoPorId(int id)
    {
        return _gestorRecursos.ObtenerRecursoDTOPorId(id);
    }
    
    public void AgregarRecurso(UsuarioVerificarPermisosDTO usuarioDto, string nombre, string tipo, int cantidad = 1, string? descripcion = null, ProyectoParticipantesDTO? proyectoDto = null)
    {
        _gestorRecursos.AgregarRecurso(usuarioDto, nombre, tipo, cantidad, descripcion, proyectoDto);
    }

}
