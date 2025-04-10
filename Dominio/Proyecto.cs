namespace Dominio;

public class Proyecto
{
    private string _descripcion = "";
    public string Nombre { get; set; }
    public string Descripcion {
        get => _descripcion;
        set
        {
            if (value.Length > 400)
            {
                throw new ArgumentException("La descripción del proyecto no puede exceder 400 caracteres");
            }
            _descripcion = value;
        }
        
    }
}