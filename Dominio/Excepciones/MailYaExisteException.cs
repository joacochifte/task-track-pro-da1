namespace Dominio.Excepciones;

public class MailYaExisteException : Exception
{
    public MailYaExisteException(string email)
        : base($"Ya existe un usuario con el mail '{email}'")
    {
    }
}