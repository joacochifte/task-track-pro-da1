using DTO;
using Dominio;

namespace Gestores.Interfaces;

public interface IGestorRecursos
{
    public List<Recurso> Recursos { get; }

    public List<RecursoDTO> ObtenerRecursos();
    
    public void AgregarRecurso(UsuarioVerificarPermisosDTO usuarioDTO, RecursoDTO recursoDTO);

    public void AgregarRecurso(UsuarioVerificarPermisosDTO usuarioDTO, string nombre, string tipo, int cantidad = 1, string? descripcion = null,
        ProyectoParticipantesDTO? proyectoDTO = null);

    public void EliminarRecurso(UsuarioVerificarPermisosDTO usuarioDTO, string nombre);

    public void ModificarNombre(UsuarioVerificarPermisosDTO usuarioDTO, string antiguoNombre, string nuevoNombre);

    public void ModificarTipo(UsuarioVerificarPermisosDTO usuarioDTO, string nombre, string nuevoTipo);

    public void ModificarDescripcion(UsuarioVerificarPermisosDTO usuarioDTO, string nombre, string nuevaDescripcion);

    public void ModificarCantidad(UsuarioVerificarPermisosDTO usuarioDTO, string nombre, int nuevaCantidad);

    public RecursoDTO ObtenerRecursoDTOPorId(int id);

    public List<RecursoResumenDTO> RecursosNoAsignadosATarea(TareaAsignadosDTO tareaDTO);
    
}