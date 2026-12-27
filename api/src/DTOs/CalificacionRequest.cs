using System.ComponentModel.DataAnnotations;

namespace Api.DTOs;

public record Calificacion(
    [Required(ErrorMessage = "Campo obligatorio")]
    [Range(1.0, 7.0, ErrorMessage = "Nota debe ir entre 1.0 y 7.0.")]
    double? Nota,


    [Required(ErrorMessage = "Campo obligatorio")]
    [Range(0, 100, ErrorMessage = "Porcentaje debe ir entre 0 y 100.")]
    int? Porcentaje
);
