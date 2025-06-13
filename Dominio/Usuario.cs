using System.Text.RegularExpressions;
using Dominio.Helpers;

namespace Dominio;

public class Usuario : EntidadBase
{
    private string _nombre = "Sin nombre";
    private string _apellido = "Sin apellido";
    private string _email = "default@mail.com";
    private byte[] _sal = [];
    private byte[] _hashContrasena = [];
    private DateTime _fechaNacimiento;

    public Usuario(): this("Usuario123!") { }
    
    public Usuario(string contrasena)
    {
        SetearContrasena(contrasena);
    }

    public Usuario(string nombre, string apellido, string email, DateTime fechaNac, string contrasena) :
        this(contrasena)
    {
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        FechaNacimiento = fechaNac;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Usuario usuario)
        {
            return usuario.Email == Email;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    } 
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Nombre inválido");
            }
            _nombre = value;
        }
    }

    public string Apellido
    {
        get => _apellido;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Apellido inválido");
            }
            _apellido = value;
        }
    }

    public DateTime FechaNacimiento
    {
        get => _fechaNacimiento;
        set
        {
            Validaciones.ValidarEsMayorDeEdad(value);
            _fechaNacimiento = value;
        }
    }
    public bool EsAdminSistema { get; set; } = false;
    public List<Proyecto> ProyectosEnLosQueEsMiembro { get; set; } = [];
    public List<Tarea> TareasAsignadas { get; set; } = [];
    public List<Alerta> Alertas { get; } = [];
    public string Email {
        get => _email;
        set
        {
            Validaciones.ValidarEsMailValido(value);
            _email = value;
        } 
    }

    public void ModificarContrasena(string antiguaContrasena, string nuevaContrasena)
    {
        if (!HelperContrasena.Comparar(antiguaContrasena, _sal, _hashContrasena))
        {
            throw new ArgumentException("Contrasena incorrecta");
        }
        SetearContrasena(nuevaContrasena);
    }

    public string ResetearContrasena()
    {
        string nuevaContrasena = HelperContrasena.GenerarContrasena();
        SetearContrasena(nuevaContrasena);
        return nuevaContrasena;
    }

    public void RestablecerContrasenaPorDefecto()
    {
        SetearContrasena("Usuario123!");
    }
    
    public bool ComprobarContrasena(string contrasena)
    {
        return HelperContrasena.Comparar(contrasena, _sal, _hashContrasena);
    }
    
    public void AsignarAProyecto(Proyecto proyecto)
    {
        if (!ProyectosEnLosQueEsMiembro.Contains(proyecto))
        {
            ProyectosEnLosQueEsMiembro.Add(proyecto); 
        }
    }

    private void SetearContrasena(string nuevaContrasena)
    {
        HelperContrasena.ValidarFormato(nuevaContrasena);
        (_hashContrasena, _sal) = HelperContrasena.Hashear(nuevaContrasena);
    }
    
    public void AgregarAlerta(Alerta alerta)
    {
        if (!Alertas.Contains(alerta)) Alertas.Add(alerta);
    }

    public void MarcarAlertaComoVista(string tituloAlerta)
    {
        if (Alertas.All(a => a.Titulo != tituloAlerta))
        {
            throw new ArgumentException("No existe una alerta con ese titulo.");
        }
        Alertas.First(a => a.Titulo == tituloAlerta).Vista = true;
    }
    
    
}