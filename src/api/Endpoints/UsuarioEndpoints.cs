using System.Security.Claims;
using api.Domain.Enum;
using api.Service;

namespace api.Endpoints;

public record CadastrarInstrutorRequest(string Email, string Senha, string Nome, string Telefone, Especialidade Especialidade);

public record CadastrarAlunoRequest(
    string Email, string Senha, string Telefone, string? Observacoes, DateOnly DataNascimento);

public record PromoverInstrutorRequest(string Nome, string Telefone, Especialidade Especialidade);

// Id é o do perfil (Instrutores/Alunos); UsuarioId é o do login.
public record PerfilCriadoResponse(int Id, int UsuarioId);

public static class UsuarioEndpoints
{
    public static void MapUsuarioEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/usuarios").WithTags("Usuários");

        grupo.MapPost("/instrutores", CadastrarInstrutorAsync).RequireAuthorization(Politicas.SomenteAdmin);
        grupo.MapPost("/alunos", CadastrarAlunoAsync).RequireAuthorization(Politicas.Equipe);
        grupo.MapPost("/{id:int}/instrutor", PromoverAsync).RequireAuthorization(Politicas.SomenteAdmin);
        grupo.MapPost("/{id:int}/bloquear", BloquearAsync).RequireAuthorization(Politicas.SomenteAdmin);
        grupo.MapPost("/{id:int}/desbloquear", DesbloquearAsync).RequireAuthorization(Politicas.SomenteAdmin);
    }

    private static async Task<IResult> CadastrarInstrutorAsync(CadastrarInstrutorRequest r, UsuarioService service)
    {
        var instrutor = await service.CadastrarInstrutorAsync(r.Email, r.Senha, r.Nome, r.Telefone, r.Especialidade);
        return Criado(instrutor.Id, instrutor.UserId);
    }

    private static async Task<IResult> CadastrarAlunoAsync(CadastrarAlunoRequest r, UsuarioService service)
    {
        var aluno = await service.CadastrarAlunoAsync(r.Email, r.Senha, r.Telefone, r.Observacoes, r.DataNascimento);
        return Criado(aluno.Id, aluno.UserId);
    }

    private static async Task<IResult> PromoverAsync(int id, PromoverInstrutorRequest r, UsuarioService service)
    {
        var instrutor = await service.PromoverAInstrutorAsync(id, r.Nome, r.Telefone, r.Especialidade);
        return Criado(instrutor.Id, instrutor.UserId);
    }

    private static async Task<IResult> BloquearAsync(int id, ClaimsPrincipal user, UsuarioService service)
    {
        await service.BloquearAsync(id, user.UsuarioId());
        return Results.NoContent();
    }

    private static async Task<IResult> DesbloquearAsync(int id, UsuarioService service)
    {
        await service.DesbloquearAsync(id);
        return Results.NoContent();
    }

    // Id do usuário logado, lido do token.
    public static int UsuarioId(this ClaimsPrincipal user) => int.Parse(user.FindFirstValue("sub")!);

    private static IResult Criado(int id, int usuarioId) =>
        Results.Json(new PerfilCriadoResponse(id, usuarioId), statusCode: StatusCodes.Status201Created);
}
