namespace Dominio.Excepciones;

public class NoAutorizadoException(string message) : Exception($"No autorizado: {message}");