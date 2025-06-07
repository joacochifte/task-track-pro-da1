using Controllers;
using DTO;
using Blazored.LocalStorage;
using Gestores.Interfaces;

namespace InterfazUsuario.Data;

public class LogicaSesion
{
    private ControllerGestorUsuarios _controller;
    
    public LogicaSesion(ControllerGestorUsuarios controller, ILocalStorageService localStorage)
    {
        _controller = controller;
        _localStorage = localStorage;
    }

    private const string ClaveUsuario = "usuarioId";
    
    private readonly ILocalStorageService _localStorage;
    private IGestorUsuarios _gu;

    public async Task IniciarSesion(string email, string contrasena)
    {
        var usuario = _controller.IniciarSesion(email, contrasena);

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