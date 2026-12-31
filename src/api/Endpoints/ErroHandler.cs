using api.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace api.Endpoints;

// Converte exceções de regra de negócio em ProblemDetails. O resto continua sendo 500.
public class ErroHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        (int Status, string Mensagem)? erro = exception switch
        {
            NaoEncontradoException e => (StatusCodes.Status404NotFound, e.Message),
            ConflitoException e => (StatusCodes.Status409Conflict, e.Message),
            DomainException e => (StatusCodes.Status400BadRequest, e.Message),
            // Dois pedidos simultâneos passam pela checagem; o índice único barra o segundo.
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }
                => (StatusCodes.Status409Conflict, "Registro duplicado."),
            _ => null,
        };

        if (erro is null)
            return false;

        context.Response.StatusCode = erro.Value.Status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = { Status = erro.Value.Status, Title = erro.Value.Mensagem },
        });
    }
}
