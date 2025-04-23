using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Dominio;

public class Usuario
{
    private string _email = "default@mail.com";
    private byte[] _sal = [];
    private byte[] _hashContrasena = [];
    

    public Usuario(): this("Usuario123!")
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
    public List<Proyecto> ProyectosEnLosQueEsMiembro { get; set; } = [];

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
        string nuevaContrasena = GenerarContrasena();
        var (hash, sal) = HashearContrasena(nuevaContrasena);
        _sal = sal;
        _hashContrasena = hash;

        return nuevaContrasena;
    }

    public void RestablecerContrasenaPorDefecto()
    {
        var (hash, sal) = HashearContrasena("Usuario123!");
        _sal = sal;
        _hashContrasena = hash;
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
    
    // Método realizado con ayuda de IA
    private static string GenerarContrasena()
    {
        const string mayusculas = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
        const string minusculas = "abcdefghijklmnñopqrstuvwxyz";
        const string digitos = "0123456789";
        const string especiales = "!@#$%^&*()-_=+[]{}|;:,.<>?";

        const int largo = 10;
        
        var random = new Random();
        var contrasena = new StringBuilder();
        
        contrasena.Append(mayusculas[random.Next(mayusculas.Length)]);
        contrasena.Append(minusculas[random.Next(minusculas.Length)]);
        contrasena.Append(digitos[random.Next(digitos.Length)]);
        contrasena.Append(especiales[random.Next(especiales.Length)]);

        const string todos = mayusculas + minusculas + digitos + especiales;
        for (int i = contrasena.Length; i < largo; i++)
        {
            contrasena.Append(todos[random.Next(todos.Length)]);
        }
        
        return new string(contrasena.ToString().OrderBy(_ => random.Next()).ToArray());
    }
    
    public void AsignarAProyecto(Proyecto proyecto)
    {
        if (!ProyectosEnLosQueEsMiembro.Contains(proyecto))
        {
            ProyectosEnLosQueEsMiembro.Add(proyecto); 
        }
    }
}