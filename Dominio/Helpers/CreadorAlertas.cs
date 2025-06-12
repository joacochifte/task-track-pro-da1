namespace Dominio.Helpers;

public class CreadorAlertas
{
    public static Alerta CrearAlertaAtraso(string tituloTarea)
    {
        var alerta = new Alerta
        {
            Titulo = TituloAlertaAtraso(tituloTarea),
            Mensaje = MensajeAlertaAtraso(tituloTarea)
        };

        return alerta;
    }

    public static Alerta CrearAlertaModificacionDuracion(string tituloTarea, int nuevaDuracion)
    {
        var alerta = new Alerta
        {
            Titulo = TituloAlertaModificacionDuracion(tituloTarea),
            Mensaje = MensajeAlertaModificacionDuracion(tituloTarea, nuevaDuracion)
        };

        return alerta;
    }
    
    private static string TituloAlertaAtraso(string tituloTarea)
    {
        return $"Atraso tarea {tituloTarea} - {ObtenerFechaActualConFormato()}";
    }

    private static string MensajeAlertaAtraso(string tituloTarea)
    {
        return $"La tarea crítica {tituloTarea} a sufrido un atraso.";
    }

    private static string TituloAlertaModificacionDuracion(string tituloTarea)
    {
        return $"Cambio duración tarea {tituloTarea} - {ObtenerFechaActualConFormato()}";
    }

    private static string MensajeAlertaModificacionDuracion(string tituloTarea, int nuevaDuracion)
    {
        return $"La nueva duración de la tarea {tituloTarea} es {nuevaDuracion}";
    }
    
    private static string ObtenerFechaActualConFormato()
    {
        return DateTime.Now.ToString("d/MM/yy HH:mm:ss");
    }
}