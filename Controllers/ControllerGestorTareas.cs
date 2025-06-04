using DTO;
using Gestores.Interfaces;

namespace Controllers;

public class ControllerGestorTareas
{
    private readonly IGestorTareas _gestorTareas;
    
    public ControllerGestorTareas(IGestorTareas gestor)
    {
        _gestorTareas = gestor;
    }
}