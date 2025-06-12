using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public static class HelperBdEnMemoria
{
    public static SqlContext ObtenerContexto(string nombreBd)
    {
        var opciones = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(nombreBd)
            .Options;
        return new SqlContext(opciones);
    }
}