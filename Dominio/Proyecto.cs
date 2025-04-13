namespace Dominio;

public class Proyecto
{
    private string _descripcion = "";
    public string Nombre { get; set; }
    public string Descripcion {
        get => _descripcion;
        set
        {
            if (!descripcionMenorIgual400(value))
            {
                throw new ArgumentException("La descripción del proyecto no puede exceder 400 caracteres");
            }
            _descripcion = value;
        }
    }

    private bool descripcionMenorIgual400(string descripcion)
    {
        return descripcion.Length <= 400;
    }
    
    public DateTime FechaInicio { get; set; }
}