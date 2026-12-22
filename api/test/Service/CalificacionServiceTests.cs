namespace Api.Test.Service;

using Api.DTOs;
using Api.Service;

public class CalificacionServiceTests
{
    private readonly CalificacionService _calificacionService;
    // Happy path
    [Fact]
    public void CalcularNotaMinimaAprobacion_TresNotasConPorcentajesSumando100_RegresaNotaMinima()
    {
        // Arrange: Preparacion de objeto 'calificaciones'
        var calificaciones = new List<Calificacion>(
            new(4.5, 30),
            new(5.7, 40),
            new(5.0, 30)
        );

        // Act: Accion sobre objeto ('calificaciones') creado anteriormente
        double notaPresentacion = _calificacionService.CalcularNotaMinimaAprobacion(calificaciones);

        // Assert: Se verifica resultado esperado
        Assert.Equal(2.305, notaPresentacion, precision: 10);
    }

    // Sad paths
    [Fact]
    public async Task CalcularNotaMinimaAprobacion_ListaVacia_LanzaExcepcion()
    {
        var calificaciones = new List<Calificacion>();

        var excepcion = await Assert.ThrowsAsync<CalificacionInvalidaException>(
            () => _calificacionService.CalcularNotaMinimaAprobacion(calificaciones)
        );

        Assert.Equal(MotivoCalificacionInvalida.ListaVacia, excepcion.ListaVacia);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task CalcularNotaMinimaAprobacion_MenosDeTresCalificaciones_LanzaExcepcion(int cantidadCalificaciones)
    {
        var calificaciones = Enumerable
            .Repeat(new Calificacion(5.8, 100/cantidadCalificaciones), cantidadCalificaciones)
            .ToList();

        var excepcion = await Assert.ThrowsAsync<CalificacionInvalidaException>(
            () => _calificacionService.CalcularNotaMinimaAprobacion(calificaciones)
        );

        Assert.Equal(MotivoCalificacionInvalida.CantidadDeNotasInsuficiente, excepcion);
    }

    [Fact]
    public async Task CalcularNotaMinimaAprobacion_SumaPorcentajesDistintoDe100_LanzaExcepcion()
    {
        var calificaciones = new List<Calificacion>(
            new(4.5, 30),
            new(5.7, 20),
            new(5.0, 30)
        );

        var excepcion = await Assert.ThrowsAsync<CalificacionInvalidaException>(
            () => _calificacionService.CalcularNotaMinimaAprobacion(calificaciones)
        );

        Assert.Equal(MotivoCalificacionInvalida.PorcentajesNoSuman100, excepcion);
    }

    [Fact]
    public async Task CalcularNotaMinimaAprobacion_ListaNull_LanzaExcepcion()
    {
        List<Calificacion> calificaciones = null!;

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _calificacionService.CalcularNotaMinimaAprobacion(calificaciones)
        );
    }
}
