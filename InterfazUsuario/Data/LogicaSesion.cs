using Blazored.LocalStorage;
using Dominio;
using Gestores.Interfaces;

namespace InterfazUsuario.Data;

public class LogicaSesion
{
    private const string UsuarioActual = "usuario_actual";
    
    private readonly ILocalStorageService _localStorage;
    private IGestorUsuarios _gu;

    public LogicaSesion(ILocalStorageService localStorage, IGestorUsuarios gestorUsuarios)
    {
        _localStorage = localStorage;
        _gu = gestorUsuarios;
    }

    public async Task IniciarSesion(string email, string contrasena)
    {
        _gu.IniciarSesion(email, contrasena);
        var usuario = _gu.ObtenerUsuarioLoggeado();
        if (usuario is not null) await _localStorage.SetItemAsync(UsuarioActual, usuario);
    }

    public async Task<bool> UsuarioActivo()
    {
        var usuario = await _localStorage.GetItemAsync<Usuario>(UsuarioActual);
        
        return usuario is not null;
    }

    public async Task<Usuario?> ObtenerUsuario()
    {
        var usuario = await _localStorage.GetItemAsync<Usuario>(UsuarioActual);
        
        return usuario;
    }

    public async Task CerrarSesion()
    {
        await _localStorage.RemoveItemAsync(UsuarioActual);
    }
}