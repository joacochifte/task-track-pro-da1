using Dominio;

namespace DataAccess.InterfacesRepositorios;

public interface IRepositorioTareas : IRepositorio<Tarea>
{
    public void EliminarRelacionSucesor(Sucesor sucesor);

    public void EliminarRelacionDependencia(Dependencia dependencia);
}