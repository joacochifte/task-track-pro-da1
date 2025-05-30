using DTO;
using Gestores.Interfaces;
namespace Controllers;

public class ControllerGestorProyectos
{
    private readonly IGestorProyectos _gestorProyectos;

    public ControllerGestorProyectos(IGestorProyectos gestorProyectos)
    {
        _gestorProyectos = gestorProyectos;
    }
}