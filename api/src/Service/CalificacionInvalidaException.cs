namespace Api.Service;

public enum MotivoCalificacionInvalida
{
    ListaVacia,
    CantidadDeNotasInsuficiente,
    PorcentajesNoSuman100
}

public sealed class CalificacionInvalidaException : Exception
{
    public MotivoCalificacionInvalida Motivo { get; }

    public CalificacionInvalidaException(MotivoCalificacionInvalida motivo)
    {
        Motivo = motivo;
    }
}
