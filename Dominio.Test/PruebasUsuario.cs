using Dominio;

namespace Dominio.Test;

[TestClass]
public class PruebasUsuario
{
    [TestMethod]
    public void CrearUsuario()
    {
        Usuario u = new Usuario();
        Assert.IsInstanceOfType(u, typeof(Usuario));
    }

    [TestMethod]
    public void AsignarNombre()
    {
        Usuario u = new Usuario();
        u.Nombre = "Nombre";
        Assert.AreEqual(u.Nombre, "Nombre");
    }

    [TestMethod]
    public void AsignarApellido()
    {
        Usuario u = new Usuario();
        u.Apellido = "Apellido";
        Assert.AreEqual(u.Apellido, "Apellido");
    }

    [TestMethod]
    public void AsignarFechaNacimiento()
    {
        Usuario u = new Usuario();
        var fechaActual = DateTime.Now;
        u.FechaNacimiento = fechaActual;
        Assert.AreEqual(u.FechaNacimiento, fechaActual);
    }

    [TestMethod]
    public void AsignarEmail()
    {
        Usuario u = new Usuario();
        u.Email = "ejemplo@mail.com";
        Assert.AreEqual(u.Email, "ejemplo@mail.com");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidEmailException))]
    public void AsignarMailInvalido()
    {
        Usuario u = new Usuario();
        u.Email = "mail inválido";
    }
}