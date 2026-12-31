using System.Security.Claims;
using api.Service;
using Microsoft.AspNetCore.Identity;

namespace api.Endpoints;

public record LoginRequest(string Email, string Senha, string? CodigoDoisFatores);

public record LoginResponse(string AccessToken, DateTime ExpiraEm);

public record AlterarSenhaRequest(string SenhaAtual, string NovaSenha);

public static class AuthEndpoints
{
    private const string CredenciaisInvalidas = "E-mail ou senha inválidos.";

    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/auth").WithTags("Auth");

        grupo.MapPost("/login", LoginAsync).AllowAnonymous();
        grupo.MapGet("/me", Me).RequireAuthorization();
        grupo.MapPost("/alterar-senha", AlterarSenhaAsync).RequireAuthorization();
    }

    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        UserManager<IdentityUser<int>> userManager,
        SignInManager<IdentityUser<int>> signInManager,
        TokenService tokenService)
    {
        // Campo ausente no JSON chega como null, mesmo com o tipo não anulável.
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
            return NaoAutorizado(CredenciaisInvalidas);

        var usuario = await userManager.FindByEmailAsync(request.Email.Trim());
        if (usuario is null)
            return NaoAutorizado(CredenciaisInvalidas);

        // lockoutOnFailure: true -> cada senha errada conta para o bloqueio (5 tentativas / 15 min).
        var resultado = await signInManager.CheckPasswordSignInAsync(usuario, request.Senha, lockoutOnFailure: true);

        if (resultado.IsLockedOut)
            return NaoAutorizado("Usuário bloqueado. Tente novamente mais tarde.");
        if (resultado.IsNotAllowed)
            return NaoAutorizado("Usuário não tem permissão para entrar.");
        if (!resultado.Succeeded)
            return NaoAutorizado(CredenciaisInvalidas);

        // A senha está certa. Se o usuário ativou 2FA, também precisa do código do autenticador.
        if (await userManager.GetTwoFactorEnabledAsync(usuario))
        {
            if (string.IsNullOrWhiteSpace(request.CodigoDoisFatores))
                return NaoAutorizado("Informe o código de dois fatores.", requerDoisFatores: true);

            var codigo = request.CodigoDoisFatores.Replace(" ", string.Empty).Replace("-", string.Empty);
            var codigoValido = await userManager.VerifyTwoFactorTokenAsync(
                usuario, userManager.Options.Tokens.AuthenticatorTokenProvider, codigo);

            if (!codigoValido)
            {
                // Código errado também conta para o bloqueio.
                await userManager.AccessFailedAsync(usuario);
                if (await userManager.IsLockedOutAsync(usuario))
                    return NaoAutorizado("Usuário bloqueado. Tente novamente mais tarde.");

                return NaoAutorizado("Código de dois fatores inválido.", requerDoisFatores: true);
            }

            // Com 2FA ligado, o CheckPasswordSignInAsync não zera as falhas: zera aqui, depois do código certo.
            await userManager.ResetAccessFailedCountAsync(usuario);
        }

        var token = await tokenService.GerarAsync(usuario);
        return Results.Ok(new LoginResponse(token.AccessToken, token.ExpiraEm));
    }

    private static async Task<IResult> AlterarSenhaAsync(
        AlterarSenhaRequest request, ClaimsPrincipal user, UsuarioService service)
    {
        await service.AlterarSenhaAsync(user.UsuarioId(), request.SenhaAtual, request.NovaSenha);
        return Results.NoContent();
    }

    // Lê direto do token: mostra quem é o dono do token e seus papéis.
    private static IResult Me(ClaimsPrincipal user) =>
        Results.Ok(new
        {
            Id = user.FindFirstValue("sub"),
            Email = user.FindFirstValue("email"),
            Papeis = user.FindAll("role").Select(c => c.Value),
        });

    private static IResult NaoAutorizado(string mensagem, bool requerDoisFatores = false) =>
        Results.Problem(
            statusCode: StatusCodes.Status401Unauthorized,
            title: mensagem,
            extensions: requerDoisFatores
                ? new Dictionary<string, object?> { ["requerDoisFatores"] = true }
                : null);
}
