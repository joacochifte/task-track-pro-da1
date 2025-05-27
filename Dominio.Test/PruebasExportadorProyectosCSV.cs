using Dominio;

namespace Dominio.Test;

[TestClass]
public class PruebasExportadorProyectosCSV
{
    [TestMethod]
    public void ExportarProyectosCSVListaVaciaRetornaStringVacio()
    {
        var exportador = new ExportadorProyectosCSV();
        var resultado = exportador.Exportar(new List<Proyecto>());

        Assert.AreEqual("", resultado);
    }
}