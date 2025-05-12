using Blazored.LocalStorage;
using Dominio;
using Gestores.Interfaces;

namespace InterfazUsuario.Data;

public class LogicaSesion
{
    private const string ClaveUsuario = "usuario_actual";
    private readonly ILocalStorageService _localStorage;
    
    private readonly IGestorUsuarios _gu;

    private Usuario? _usuarioLogeado;

    public LogicaSesion(ILocalStorageService localStorage, IGestorUsuarios gu)
    {
        _localStorage = localStorage;
        _gu = gu;
    }

    public async Task IniciarSesion(string email, string contrasena)
    {
        
        var usuario = _gu.IniciarSesion(email, contrasena);
        await _localStorage.SetItemAsync(ClaveUsuario, usuario);

        _usuarioLogeado = usuario;
    }

    public async Task CerrarSesion()
    {
        await _localStorage.RemoveItemAsync(ClaveUsuario);
        _usuarioLogeado = null;
    }

    public async Task CargarUsuarioDeLocalStorage()
    {
        var usuario =  await _localStorage.GetItemAsync<Usuario>(ClaveUsuario);
        _usuarioLogeado = usuario;
    }

    public Usuario? ObtenerUsuarioLogeado()
    {
        return _usuarioLogeado;
    }
}