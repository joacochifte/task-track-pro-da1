using Dominio;

namespace Aplicacion;

public class TareaResumenDTO
{
    public string Titulo { get; set; }
    public EstadoTarea Estado { get; set; }
    public int Duracion { get; set; }
    public int Holgura { get; set; }
    public int ComienzoMasTardio { get; set; }
    public int ComienzoMasTemprano { get; set; }
    public bool Atrasada { get; set; }
    public int Id { get; set; }
}