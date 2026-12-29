using Api.Controller;

var builder = WebApplication.CreateBuilder(args);

// Muestra errores de validacion desde el cliente
builder.Services.AddValidation();

// Muestra errores del servidor
builder.Services.AddProblemDetails();

var app = builder.Build();

// Middleware para atrapar (catch) errores de servidor.
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = (excepcion) =>
        excepcion is BadHttpRequestException badRequest
            ? badRequest.StatusCode
            : StatusCodes.Status500InternalServerError
});

app.UseHttpsRedirection();

app.MapCalificacionEndpoints();

app.Run();
