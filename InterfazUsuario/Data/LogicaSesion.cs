using Controllers;
using DTO;

namespace InterfazUsuario.Data;

public class LogicaSesion
{
    private ControllerGestorUsuarios _controller;
    
    private UsuarioDTO? _usuarioLogeado;

    public LogicaSesion(ControllerGestorUsuarios controller)
    {
        _controller = controller;
    }

    public void IniciarSesion(string email, string contrasena)
    {
        var usuario = _controller.IniciarSesion(email, contrasena);

        _usuarioLogeado = usuario;
    }

    public void CerrarSesion()
    {
        _usuarioLogeado = null;
    }

    public UsuarioDTO? ObtenerUsuarioLogeado()
    {
        return _usuarioLogeado;
    }
}