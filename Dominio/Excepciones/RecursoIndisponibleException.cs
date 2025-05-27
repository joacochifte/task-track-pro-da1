namespace Dominio.Excepciones;

public class RecursoIndisponibleException(string nombreRecurso) : Exception(
    $"No hay una cantidad suficiente del recurso {nombreRecurso} en el sistema para poder encontrar una fecha");