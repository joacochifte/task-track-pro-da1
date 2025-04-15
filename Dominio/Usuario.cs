using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Dominio;

public class Usuario
{
    private string _email = "default@mail.com";
    private byte[] _sal = [];
    private byte[] _hashContrasena = [];
    

    public Usuario()
    {
    }
    public Usuario(string contrasena)
    {
        if (!EsContrasenaValida(contrasena))
        {
            throw new ArgumentException("Contrasena invalida");
        }
        var (hash, sal) = HashearContrasena(contrasena);
        _sal = sal;
        _hashContrasena = hash;
    }

    public Usuario(string nombre, string apellido, string email, DateTime fechaNac, string contrasena) :
        this(contrasena)
    {
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        FechaNacimiento = fechaNac;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Usuario usuario)
        {
            return usuario.Email == this.Email;
        }

        return false;
    }

    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
    public bool EsAdminSistema { get; set; } = false;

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

    public void ModificarContrasena(string antiguaContrasena, string nuevaContrasena)
    {
        if (!EsContrasenaValida(nuevaContrasena))
        {
            throw new ArgumentException("Contrasena invalida");
        }
        if (!ComprobarContrasena(antiguaContrasena))
        {
            throw new ArgumentException("Contrasena incorrecta");
        }
        var (hash, sal) = HashearContrasena(nuevaContrasena);
        _sal = sal;
        _hashContrasena = hash;
    }

    internal string ResetearContrasena()
    {
        string nuevaContrasena = "Nueva_Contraseña1";
        var (hash, sal) = HashearContrasena(nuevaContrasena);
        _sal = sal;
        _hashContrasena = hash;

        return nuevaContrasena;
    }
    
    private static bool EsMailValido(string email)
    {
        return Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$");
    }

    private static bool EsContrasenaValida(string contrasena)
    {
        var largoCorrecto = contrasena.Length >= 8;
        var tieneMayusculas = contrasena.Any(char.IsUpper);
        var tieneMinusculas = contrasena.Any(char.IsLower);
        var tieneNumero = contrasena.Any(char.IsDigit);
        var tieneCaracterEspecial = contrasena.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
        return largoCorrecto && tieneMayusculas && tieneMinusculas && tieneNumero && tieneCaracterEspecial;
    }

    public bool ComprobarContrasena(string contrasena)
    {
        var hasher = new Rfc2898DeriveBytes(contrasena, _sal, 100000, HashAlgorithmName.SHA256);
        var hash = hasher.GetBytes(32);
        
        return hash.SequenceEqual(_hashContrasena);
    }

    private static (byte[] hash, byte[] sal) HashearContrasena(string contrasena)
    {
        var sal = RandomNumberGenerator.GetBytes(16);
        var hasher = new Rfc2898DeriveBytes(contrasena, sal, 100000, HashAlgorithmName.SHA256);

        var hash = hasher.GetBytes(32);
        return (hash, sal);
    }
    
}