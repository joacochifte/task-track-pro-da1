using DTO;
using Dominio;

namespace Gestores.Interfaces;

public interface IGestorUsuarios
{
    public List<UsuarioDTO> UsuariosDTO { get; }
    
    public void AgregarUsuario(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO);

    public void AgregarAdministrador(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena, UsuarioVerificarPermisosDTO? usuarioQueRealizaOperacionDTO);

    public UsuarioDTO IniciarSesionDTO(string email, string contrasena);

    public string ResetearContrasena(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO);

    public void RestablecerContrasenaPorDefecto(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO);
    
    public void EliminarUsuario(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO);

    public UsuarioDTO ObtenerUsuarioDTOPorId(int id);

    public void ModificarNombre(string email, string nuevoNombre, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO);

    public void ModificarApellido(string email, string nuevoApellido, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO);

    public void ModificarEmail(string antiguoEmail, string nuevoEmail, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO);

    public void ModificarContrasena(int usuarioId, string antiguaContrasena, string nuevaContrasena);

    public bool HayUsuarios();

    public List<UsuarioResumenDTO> MiembrosDisponiblesParaAgregarAProyecto(ProyectoParticipantesDTO proyectoDTO);

    public List<UsuarioResumenDTO> MiembrosDelProyectoNoAsignadosATarea(ProyectoParticipantesDTO proyectoDTO, TareaAsignadosDTO tareaDTO);
    
    public List<AlertaDTO> ObtenerAlertasDeUsuario(int idUsuario);

    public void MarcarAlertaComoVista(int idUsuario, string tituloAlerta);
}