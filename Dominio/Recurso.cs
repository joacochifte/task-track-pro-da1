namespace Dominio;

public class Recurso
{
    private string _nombre = "Sin nombre";
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (value == null || value.Trim() == "") throw new ArgumentException("El nombre no puede ser vacío");
            _nombre = value;
        }
    }
}