namespace Dominio;

public class Recurso
{
    private string _nombre = "Sin nombre";
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value)) 
                throw new ArgumentException("El nombre no puede ser vacío");
            _nombre = value;
        }
    }

    public string Tipo { get; set; } = "Sin tipo";
}