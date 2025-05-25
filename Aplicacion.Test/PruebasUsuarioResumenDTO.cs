namespace Aplicacion.Test;

[TestClass]
public class PruebasUsuarioResumenDTO
{
    [TestMethod]
    public void CrearUsuarioResumenDTO()
    {
        UsuarioResumenDTO usuarioResumen = new UsuarioResumenDTO();
        Assert.IsInstanceOfType<UsuarioResumenDTO>(usuarioResumen);
    }
    
    [TestMethod]
    public void AsignarNombre()
    {
        UsuarioResumenDTO usuarioResumen = new UsuarioResumenDTO();
        usuarioResumen.Nombre = "Nombre";
        Assert.AreEqual(usuarioResumen.Nombre, "Nombre");
    }
    
    [TestMethod]
    public void AsignarApellido()
    {
        UsuarioResumenDTO usuarioResumen = new UsuarioResumenDTO();
        usuarioResumen.Apellido = "Apellido";
        Assert.AreEqual(usuarioResumen.Apellido, "Apellido");
    }
    
    [TestMethod]
    public void AsignarEmail()
    {
        UsuarioResumenDTO usuarioResumen = new UsuarioResumenDTO();
        usuarioResumen.Email = "usuario@email.com";
        Assert.AreEqual(usuarioResumen.Email, "usuario@email.com");
    }
    
    [TestMethod]
    public void AsignarFechaNacimiento()
    {
        UsuarioResumenDTO usuarioResumen = new UsuarioResumenDTO();
        var fechaEjemplo = new DateTime(2000, 01, 01);
        usuarioResumen.FechaNacimiento = fechaEjemplo;
        Assert.AreEqual(usuarioResumen.FechaNacimiento, fechaEjemplo);
    }
    
    [TestMethod]
    public void AsignarId()
    {
        UsuarioResumenDTO usuarioResumen = new UsuarioResumenDTO();
        usuarioResumen.Id = 1;
        Assert.AreEqual(usuarioResumen.Id, 1);
    }
}