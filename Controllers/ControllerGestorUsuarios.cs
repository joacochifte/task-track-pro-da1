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

    public List<UsuarioResumenDTO> MiembrosDisponiblesParaAgregarAProyecto(ProyectoParticipantesDTO proyectoDto)
    {
        return _gu.MiembrosDisponiblesParaAgregarAProyecto(proyectoDto);
    }

    public List<UsuarioResumenDTO> MiembrosDelProyectoNoAsignadosATarea(ProyectoParticipantesDTO proyectoDto,
        TareaAsignadosDTO tareaDto)
    {
        return _gu.MiembrosDelProyectoNoAsignadosATarea(proyectoDto, tareaDto);
    }
    
    public void ModificarContrasena(int usuarioId, string antiguaContrasena, string nuevaContrasena)
    {
        _gu.ModificarContrasena(usuarioId, antiguaContrasena, nuevaContrasena);
    }
    
    public void AgregarUsuario(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDto)
    {
        _gu.AgregarUsuario(nombre, apellido,  email, fechaNacimiento, contrasena, usuarioQueRealizaOperacionDto);
    }
    
    public void AgregarAdministrador(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDto)
    {
        _gu.AgregarAdministrador(nombre, apellido,  email, fechaNacimiento, contrasena, usuarioQueRealizaOperacionDto);
    }
    
    public void EliminarUsuario(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDto)
    {
        _gu.EliminarUsuario(email, usuarioQueRealizaOperacionDto);
    }
    
    public void ModificarNombre(string email, string nuevoNombre,
        UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDto)
    {
        _gu.ModificarNombre(email, nuevoNombre, usuarioQueRealizaOperacionDto);
    }
        
    public void ModificarApellido(string email, string nuevoApellido,
        UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDto)
    {
        _gu.ModificarApellido(email, nuevoApellido, usuarioQueRealizaOperacionDto);
    }
        
    public void ModificarEmail(string email, string nuevoApellido,
        UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDto)
    {
        _gu.ModificarEmail(email, nuevoApellido, usuarioQueRealizaOperacionDto);
    }
    
    public string ResetearContrasena(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDto)
    {
        return _gu.ResetearContrasena(email, usuarioQueRealizaOperacionDto);
    }
    
    public void RestablecerContrasenaPorDefecto(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDto)
    {
        _gu.RestablecerContrasenaPorDefecto(email, usuarioQueRealizaOperacionDto);
    }
}