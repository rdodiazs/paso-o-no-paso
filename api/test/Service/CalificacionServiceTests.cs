using Api.DTOs;
using Api.Service;

namespace Api.Test.Service;

public class CalificacionServiceTests
{
    // Happy path
    [Fact]
    public void CalcularNotaMinimaAprobacion_TresNotasConPorcentajesSumando100_RegresaNotaMinima()
    {
        // Arrange: Preparacion de objeto 'calificaciones'
        List<Calificacion> calificaciones = [
            new(4.5, 30),
            new(5.7, 40),
            new(5.0, 30)
        ];

        // Act: Accion sobre objeto ('calificaciones') creado anteriormente
        double notaPresentacion = CalificacionService.CalcularNotaMinimaAprobacion(calificaciones);

        // Assert: Se verifica resultado esperado
        Assert.Equal(2.305, notaPresentacion, precision: 10);
    }

    // Sad paths
    [Fact]
    public void CalcularNotaMinimaAprobacion_ListaVacia_LanzaExcepcion()
    {
        var calificaciones = new List<Calificacion>();

        var excepcion = Assert.Throws<CalificacionInvalidaException>(
            () => CalificacionService.CalcularNotaMinimaAprobacion(calificaciones)
        );

        Assert.Equal(MotivoCalificacionInvalida.ListaVacia, excepcion.Motivo);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void CalcularNotaMinimaAprobacion_MenosDeTresCalificaciones_LanzaExcepcion(int cantidadCalificaciones)
    {
        var calificaciones = Enumerable
            .Repeat(new Calificacion(5.8, 100 / cantidadCalificaciones), cantidadCalificaciones)
            .ToList();

        var excepcion = Assert.Throws<CalificacionInvalidaException>(
            () => CalificacionService.CalcularNotaMinimaAprobacion(calificaciones)
        );

        Assert.Equal(MotivoCalificacionInvalida.CantidadDeNotasInsuficiente, excepcion.Motivo);
    }

    [Fact]
    public void CalcularNotaMinimaAprobacion_SumaPorcentajesDistintoDe100_LanzaExcepcion()
    {
        List<Calificacion> calificaciones = [
            new(4.5, 30),
            new(5.7, 20),
            new(5.0, 30)
        ];

        var excepcion = Assert.Throws<CalificacionInvalidaException>(
            () => CalificacionService.CalcularNotaMinimaAprobacion(calificaciones)
        );

        Assert.Equal(MotivoCalificacionInvalida.PorcentajesNoSuman100, excepcion.Motivo);
    }

    [Fact]
    public void CalcularNotaMinimaAprobacion_ListaNull_LanzaExcepcion()
    {
        List<Calificacion> calificaciones = null!;

        Assert.Throws<ArgumentNullException>(
            () => CalificacionService.CalcularNotaMinimaAprobacion(calificaciones)
        );
    }
}
