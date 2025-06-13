using System.Text.RegularExpressions;

namespace Dominio.Helpers;

public static class Validaciones
{
    
    public static void ValidarQueFechaEsActualOFutura(DateTime fecha)
    {
        if (FechaActualOFutura(fecha))
        {
            throw new ArgumentException("La fecha de inicio no puede ser anterior a hoy.");
        }
    }

    public static void ValidarQueLargoEsMenorOIgualA400Caracteres(string texto)
    {
        if (LargoMenorOIgualA400Caracteres(texto))
        {
            throw new ArgumentException("La descripción del proyecto no puede exceder 400 caracteres");
        }
    }

    public static void ValidarEsPositivo(int numero, string mensajeError)
    {
        if (numero < 0)
        {
            throw new ArgumentException(mensajeError);
        }
    }

    public static void ValidarEsMailValido(string email)
    {
        if (!EsMailValido(email))
        {
            throw new ArgumentException("Formato de mail inválido");
        }
    }

    public static void ValidarContrasena(string contrasena)
    {
        if (!EsContrasenaValida(contrasena))
        {
            throw new ArgumentException("Contraseña inválida");
        }
    }

    public static void ValidarEsMayorDeEdad(DateTime fechaNacimiento)
    {
        if (!EsMayorDeEdad(fechaNacimiento))
        {
            throw new ArgumentException("El usuario debe ser mayor de edad");
        }
    }
    
    private static bool EsMailValido(string email)
    {
        return Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$");
    }
    
    private static bool LargoMenorOIgualA400Caracteres(string texto)
    {
        return texto.Length <= 400;
    }

    private static bool FechaActualOFutura(DateTime fecha)
    {
        return fecha >= DateTime.Today;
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
    
    private static bool EsMayorDeEdad(DateTime fechaNacimiento)
    {
        var hoy = DateTime.Today;
        var edad = hoy.Year - fechaNacimiento.Year;
        if (fechaNacimiento.Date > hoy.AddYears(-edad)) // Caso borde: Aún no cumplió 18 pero lo hace este año.
        {
            edad--;
        }
        return edad >= 18;
    }
    
}