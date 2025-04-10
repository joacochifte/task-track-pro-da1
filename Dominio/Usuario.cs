namespace Dominio;

public class Usuario
{
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
    public string Email { get; set; } = "default@mail.com";
}