namespace Dominio;

public class Alerta
{
    public int Id { get; set; }
    
    private string _titulo = "Sin título";
    public bool Vista { get; set; }

    public string Titulo
    {
        get => _titulo;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("El título no puede ser vacío.");
            _titulo = value;
        }
    }

    public string Mensaje { get; set; } = "";

    public override bool Equals(object? obj)
    {
        if (obj is Alerta a)
        {
            return a.Titulo == Titulo;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return Titulo.GetHashCode();
    }
}