namespace Dominio;

public class Recurso
{
    private string _nombre = "Sin nombre";
    private string _tipo = "Sin tipo";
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

    public string Tipo
    {
        get => _tipo;
        set
        {
            if (value == null || value.Trim() == "") throw new ArgumentException("El tipo no puede ser vacío");
            _tipo = value;
        }
    }
}