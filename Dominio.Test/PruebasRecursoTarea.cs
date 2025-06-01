namespace Dominio.Test;

[TestClass]
public class PruebasRecursoTarea
{
    [TestMethod]
    public void ConstruirRecursoTarea()
    {
        var recursoTarea = new RecursoTarea();
        Assert.IsInstanceOfType<RecursoTarea>(recursoTarea);
    }
}