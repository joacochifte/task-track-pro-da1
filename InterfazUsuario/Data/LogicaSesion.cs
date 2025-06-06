using Blazored.LocalStorage;
using Dominio;
using Gestores.Interfaces;

namespace InterfazUsuario.Data;

public class LogicaSesion
{
    private const string ClaveUsuario = "usuarioId";
    
    private readonly ILocalStorageService _localStorage;
    private IGestorUsuarios _gu;

    public LogicaSesion(IGestorUsuarios gu, ILocalStorageService localStorage)
    {
        _gu = gu;
        _localStorage = localStorage;
    }

    public async Task IniciarSesion(string email, string contrasena)
    {
        var usuario = _gu.IniciarSesion(email, contrasena);

        await _localStorage.SetItemAsync(ClaveUsuario, usuario.Id);
    }

    public async Task CerrarSesion()
    {
        await _localStorage.RemoveItemAsync(ClaveUsuario);
    }

    public async Task<int> ObtenerUsuarioLogeado()
    {
        var usuario = await _localStorage.GetItemAsync<int>(ClaveUsuario);
        return usuario;
    }
}