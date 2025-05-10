using Dominio;
using Gestores.Interfaces;

namespace InterfazUsuario.Data;

public class LogicaSesion
{
    private IGestorUsuarios _gu;

    private Usuario? _usuarioLogeado;

    public LogicaSesion(IGestorUsuarios gu)
    {
        _gu = gu;
    }

    public void IniciarSesion(string email, string contrasena)
    {
        var usuario = _gu.IniciarSesion(email, contrasena);

        _usuarioLogeado = usuario;
    }

    public void CerrarSesion()
    {
        _usuarioLogeado = null;
    }

    public Usuario? ObtenerUsuarioLogeado()
    {
        return _usuarioLogeado;
    }
}