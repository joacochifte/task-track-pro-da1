using Dominio.InterfacesExportadores;
using Gestores.Exportadores;

namespace Gestores
{
    public static class ExportadorProyectosFactory
    {
        public static IExportadorProyectos Crear(string tipo)
        {
            return tipo.ToLower() switch
            {
                "json" => new ExportadorProyectosJSON(),
                "csv" => new ExportadorProyectosCSV(),
                _ => throw new ArgumentException($"Tipo de exportador '{tipo}' no es válido")
            };
        }
    }
}