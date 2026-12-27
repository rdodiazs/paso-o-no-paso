using Api.DTOs;
using Api.Service;

namespace Api.Controller;

public static class CalificacionController
{
    public static void MapCalificacionEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/v1");

        grupo.MapPost("/nota-minima", (List<Calificacion> calificaciones) =>
        {
            try
            {
                double notaMinima = CalificacionService.CalcularNotaMinimaAprobacion(calificaciones);

                return Results.Ok(new CalificacionResponse(notaMinima));
            }

            catch (CalificacionInvalidaException excepcion)
            {
                string detalle = excepcion.Motivo switch
                {
                    MotivoCalificacionInvalida.ListaVacia => "La lista de notas está vacía.",

                    MotivoCalificacionInvalida.CantidadDeNotasInsuficiente => "Debes subir al menos tres notas con sus porcentajes.",

                    MotivoCalificacionInvalida.PorcentajesNoSuman100 => "Los porcentajes deben sumar 100.",

                    _ => "Tu solicitud contiene calificaciones inválidas."
                };

                return Results.Problem(
                    title: "Petición inválida.",
                    detail: detalle,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }
        });
    }
}
