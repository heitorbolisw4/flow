using api.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace api.Service;

public static class IdentityResultExtensions
{
    // Transforma erro do Identity em exceção de domínio (400, ou 409 se for conflito).
    public static void LancarSeFalhou(this IdentityResult resultado)
    {
        if (resultado.Succeeded)
            return;

        var mensagem = string.Join(" ", resultado.Errors.Select(e => e.Description).Distinct());

        if (resultado.Errors.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail)
                                             or nameof(IdentityErrorDescriber.DuplicateUserName)
                                             or nameof(IdentityErrorDescriber.UserAlreadyInRole)
                                             or nameof(IdentityErrorDescriber.ConcurrencyFailure)))
            throw new ConflitoException(mensagem);

        throw new DomainException(mensagem);
    }
}
