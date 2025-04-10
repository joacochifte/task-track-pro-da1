using System.Text.RegularExpressions;

namespace Dominio;

public class Usuario
{
    private string _email = "default@mail.com";
    private string _contrasena;

    public Usuario()
    {
        _contrasena = "";
    }
    public Usuario(string contrasena)
    {
        _contrasena = contrasena;
    }
    
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
    public string Email {
        get => _email;
        set
        {
            if (!EsMailValido(value))
            {
                throw new ArgumentException("Formato de mail inválido");
            }
            _email = value;
        } 
    }

    private bool EsMailValido(string email)
    {
        return Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$");
    }

    public bool ComprobarContrasena(string contrasena)
    {
        return contrasena == _contrasena;
    }
}