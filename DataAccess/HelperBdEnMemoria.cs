using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public static class HelperBdEnMemoria
{
    public static SqlContext ObtenerContexto()
    {
        var opciones = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TaskTrackPro")
            .Options;
        return new SqlContext(opciones);
    }
}