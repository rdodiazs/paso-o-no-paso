using Api.DTOs;

namespace Api.Service;

public static class CalificacionService
{
    public static double CalcularNotaMinimaAprobacion(List<Calificacion> calificaciones)
    {
        ArgumentNullException.ThrowIfNull(calificaciones);

        if (calificaciones.Count == 0)
        {
            throw new CalificacionInvalidaException(MotivoCalificacionInvalida.ListaVacia);
        }

        if (calificaciones.Count < 3)
        {
            throw new CalificacionInvalidaException(MotivoCalificacionInvalida.CantidadDeNotasInsuficiente);
        }

        if (calificaciones.Sum(calificacion => calificacion.Porcentaje) != 100)
        {
            throw new CalificacionInvalidaException(MotivoCalificacionInvalida.PorcentajesNoSuman100);
        }

        double notaPresentacion = calificaciones.Sum(calificacion => calificacion.Nota!.Value * (calificacion.Porcentaje!.Value / 100.0));

        return (4.0 - (0.6 * notaPresentacion)) / 0.4;
    }
}
