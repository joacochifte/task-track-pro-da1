using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Dominio;

public static class HelperContrasena
{
    private static bool EsContrasenaValida(string contrasena)
    {
        var largoCorrecto = contrasena.Length >= 8;
        var tieneMayusculas = contrasena.Any(char.IsUpper);
        var tieneMinusculas = contrasena.Any(char.IsLower);
        var tieneNumero = contrasena.Any(char.IsDigit);
        var tieneCaracterEspecial = contrasena.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
        return largoCorrecto && tieneMayusculas && tieneMinusculas && tieneNumero && tieneCaracterEspecial;
    }
    
    public static void ValidarContrasena(string contrasena)
    {
        if (!EsContrasenaValida(contrasena))
        {
            throw new ArgumentException("Contrasena invalida");
        }
    }
    public static bool ComprobarContrasena(string contrasena, byte[] sal, byte[] hashEsperado)
    {
        var hasher = new Rfc2898DeriveBytes(contrasena, sal, 100000, HashAlgorithmName.SHA256);
        var hashCalculado = hasher.GetBytes(32);
        return hashCalculado.SequenceEqual(hashEsperado);
    }


    public static (byte[] hash, byte[] sal) HashearContrasena(string contrasena)
    {
        var sal = RandomNumberGenerator.GetBytes(16);
        var hasher = new Rfc2898DeriveBytes(contrasena, sal, 100000, HashAlgorithmName.SHA256);

        var hash = hasher.GetBytes(32);
        return (hash, sal);
    }
    
    public static string GenerarContrasena()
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
}
