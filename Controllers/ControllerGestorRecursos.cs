using DTO;
using Gestores.Interfaces;

namespace Controllers;

public class ControllerGestorRecursos
{
    private readonly IGestorRecursos _gestorRecursos;

    public ControllerGestorRecursos(IGestorRecursos gestor)
    {
        _gestorRecursos = gestor;
    }
    
    public void AgregarRecurso(UsuarioVerificarPermisosDTO usuarioDTO, RecursoDTO recursoDTO)
    {
        _gestorRecursos.AgregarRecurso(usuarioDTO, recursoDTO);
    }
    
}
