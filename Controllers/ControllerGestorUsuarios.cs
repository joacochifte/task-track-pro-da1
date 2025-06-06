using DTO;
using Gestores.Interfaces;

namespace Controllers;

public class ControllerGestorUsuarios
{
    private IGestorUsuarios _gu;

    public List<UsuarioDTO> Usuarios => _gu.UsuariosDTO;
    
    public ControllerGestorUsuarios(IGestorUsuarios gu)
    {
        _gu = gu;
    }
    
    public UsuarioDTO IniciarSesion(string email, string contrasena)
    {
        return _gu.IniciarSesionDTO(email, contrasena);
    }

    public bool HayUsuarios()
    {
        return _gu.HayUsuarios();
    }

    public UsuarioDTO ObtenerUsuarioPorId(int id)
    {
        return _gu.ObtenerUsuarioDTOPorId(id);
    }

    public List<AlertaDTO> ObtenerAlertasDeUsuario(int idUsuario)
    {
        return _gu.ObtenerAlertasDeUsuario(idUsuario);
    }

    public void MarcarAlertaComoVista(int idUsuario, string tituloAlerta)
    {
        _gu.MarcarAlertaComoVista(idUsuario, tituloAlerta);
    }

    public List<UsuarioResumenDTO> MiembrosDisponiblesParaAgregarAProyecto(ProyectoParticipantesDTO proyectoDTO)
    {
        return _gu.MiembrosDisponiblesParaAgregarAProyecto(proyectoDTO);
    }

    public List<UsuarioResumenDTO> MiembrosDelProyectoNoAsignadosATarea(ProyectoParticipantesDTO proyectoDTO,
        TareaAsignadosDTO tareaDTO)
    {
        return _gu.MiembrosDelProyectoNoAsignadosATarea(proyectoDTO, tareaDTO);
    }
    
    public void ModificarContrasena(int usuarioId, string antiguaContrasena, string nuevaContrasena)
    {
        _gu.ModificarContrasena(usuarioId, antiguaContrasena, nuevaContrasena);
    }
    
    public void AgregarUsuario(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        _gu.AgregarUsuario(nombre, apellido,  email, fechaNacimiento, contrasena, usuarioQueRealizaOperacionDTO);
    }
    
    public void AgregarAdministrador(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        _gu.AgregarAdministrador(nombre, apellido,  email, fechaNacimiento, contrasena, usuarioQueRealizaOperacionDTO);
    }
    
    public void EliminarUsuario(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        _gu.EliminarUsuario(email, usuarioQueRealizaOperacionDTO);
    }
    
    public void ModificarNombre(string email, string nuevoNombre,
        UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        _gu.ModificarNombre(email, nuevoNombre, usuarioQueRealizaOperacionDTO);
    }
        
    public void ModificarApellido(string email, string nuevoApellido,
        UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        _gu.ModificarApellido(email, nuevoApellido, usuarioQueRealizaOperacionDTO);
    }
        
    public void ModificarEmail(string email, string nuevoApellido,
        UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        _gu.ModificarEmail(email, nuevoApellido, usuarioQueRealizaOperacionDTO);
    }
    
    public string ResetearContrasena(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        return _gu.ResetearContrasena(email, usuarioQueRealizaOperacionDTO);
    }
    
    public void RestablecerContrasenaPorDefecto(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        _gu.RestablecerContrasenaPorDefecto(email, usuarioQueRealizaOperacionDTO);
    }
}