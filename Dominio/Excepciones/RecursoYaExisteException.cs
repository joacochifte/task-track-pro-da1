namespace Dominio.Excepciones;

public class RecursoYaExisteException(string nombreRecurso)
    : Exception($"Ya existe recurso con el nombre {nombreRecurso}");