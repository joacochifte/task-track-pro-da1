using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Dominio;

public class Usuario : EntidadBase
{
    private string _nombre = "Sin nombre";
    private string _apellido = "Sin apellido";
    private string _email = "default@mail.com";
    private byte[] _sal = [];
    private byte[] _hashContrasena = [];
    private DateTime _fechaNacimiento;

    public Usuario(): this("Usuario123!") { }
    
    public Usuario(string contrasena)
    {
        ValidarContrasena(contrasena);
        SetearContrasena(contrasena);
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
        return obj is Usuario usuario && usuario.Email == Email;
    }

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Nombre inválido");
            }
            _nombre = value;
        }
    }

    public string Apellido
    {
        get => _apellido;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Apellido inválido");
            }
            _apellido = value;
        }
    }

    public DateTime FechaNacimiento
    {
        get => _fechaNacimiento;
        set
        {
            if (!EsMayorDeEdad(value))
            {
                throw new ArgumentException("El usuario debe ser mayor de edad");
            }
            _fechaNacimiento = value;
        }
    }
    public bool EsAdminSistema { get; set; } = false;
    public List<Proyecto> ProyectosEnLosQueEsMiembro { get; set; } = [];
    public List<Tarea> TareasAsignadas { get; set; } = [];
    public List<Alerta> Alertas { get; } = [];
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
        ValidarContrasena(nuevaContrasena);
        if (!ComprobarContrasena(antiguaContrasena))
        {
            throw new ArgumentException("Contrasena incorrecta");
        }
        SetearContrasena(nuevaContrasena);
    }

    public string ResetearContrasena()
    {
        string nuevaContrasena = GenerarContrasena();
        SetearContrasena(nuevaContrasena);

        return nuevaContrasena;
    }

    public void RestablecerContrasenaPorDefecto()
    {
        SetearContrasena("Usuario123!");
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

    private static void ValidarContrasena(string contrasena)
    {
        if (!EsContrasenaValida(contrasena))
        {
            throw new ArgumentException("Contrasena invalida");
        }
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

    private void SetearContrasena(string nuevaContrasena)
    {
        var (hash, sal) = HashearContrasena(nuevaContrasena);
        _hashContrasena = hash;
        _sal = sal;
    }
    
    private static bool EsMayorDeEdad(DateTime fechaNacimiento)
    {
        var edadEnAños = CalcularEdadEnAños(fechaNacimiento);
        var edad = edadEnAños;
        if (AunNoCumplio18PeroLoHaceEsteAño(fechaNacimiento, edadEnAños))// Caso borde: Aún no cumplió 18 pero lo hace este año.
        {
            edad--;
        }
        return edad >= 18;
    }

    private static int CalcularEdadEnAños(DateTime fechaNacimiento)
    {
        var hoy = DateTime.Today;
        var edad = hoy.Year - fechaNacimiento.Year;
        return edad;
    }
    private static bool AunNoCumplio18PeroLoHaceEsteAño(DateTime fechaNacimiento, int edadEnAños)
    {
        return fechaNacimiento.Date > DateTime.Today.AddYears(-edadEnAños);
    }
    public void AgregarAlerta(string titulo, string mensaje)
    {
        var nuevaAlerta = new Alerta() { Titulo = titulo, Mensaje = mensaje };
        if (!Alertas.Contains(nuevaAlerta)) Alertas.Add(nuevaAlerta);
    }
}