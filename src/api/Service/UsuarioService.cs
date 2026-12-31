using api.Data;
using api.Domain;
using api.Domain.Enum;
using api.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.Service;

// Cria usuário, papel e perfil juntos (RN-06): ou grava tudo, ou não grava nada.
// O UserManager usa o mesmo AppDbContext do escopo, então entra na mesma transação.
public class UsuarioService(AppDbContext db, UserManager<IdentityUser<int>> userManager)
{
    public async Task<Instrutor> CadastrarInstrutorAsync(
        string email, string senha, string nome, string telefone, Especialidade especialidade)
    {
        // Sem CommitAsync, o dispose desfaz tudo.
        await using var transacao = await db.Database.BeginTransactionAsync();

        var usuario = await CriarUsuarioAsync(email, senha, Papeis.Instrutor);
        var instrutor = Instrutor.Criar(usuario.Id, nome, telefone, especialidade);
        db.Instrutores.Add(instrutor);
        await db.SaveChangesAsync();

        await transacao.CommitAsync();
        return instrutor;
    }

    public async Task<Aluno> CadastrarAlunoAsync(
        string email, string senha, string telefone, string? observacoes, DateOnly dataNascimento)
    {
        await using var transacao = await db.Database.BeginTransactionAsync();

        var usuario = await CriarUsuarioAsync(email, senha, Papeis.Aluno);
        var aluno = Aluno.Criar(usuario.Id, telefone, observacoes, dataNascimento);
        db.Alunos.Add(aluno);
        await db.SaveChangesAsync();

        await transacao.CommitAsync();
        return aluno;
    }

    // Dá o perfil de instrutor a quem já tem conta (ex.: a dona, que é Admin e dá aulas).
    // O papel novo só aparece no próximo login, porque os papéis ficam dentro do token.
    public async Task<Instrutor> PromoverAInstrutorAsync(int usuarioId, string nome, string telefone, Especialidade especialidade)
    {
        await using var transacao = await db.Database.BeginTransactionAsync();

        var usuario = await BuscarAsync(usuarioId);
        if (await db.Instrutores.AnyAsync(i => i.UserId == usuarioId))
            throw new ConflitoException("Este usuário já é instrutor.");

        if (!await userManager.IsInRoleAsync(usuario, Papeis.Instrutor))
            (await userManager.AddToRoleAsync(usuario, Papeis.Instrutor)).LancarSeFalhou();

        var instrutor = Instrutor.Criar(usuarioId, nome, telefone, especialidade);
        db.Instrutores.Add(instrutor);
        await db.SaveChangesAsync();

        await transacao.CommitAsync();
        return instrutor;
    }

    // Bloqueio sem data para acabar (RN-07). O login já recusa quem está bloqueado.
    // Um token emitido antes continua valendo até expirar.
    public async Task BloquearAsync(int usuarioId, int solicitanteId)
    {
        if (usuarioId == solicitanteId)
            throw new DomainException("Você não pode bloquear o próprio usuário.");

        var usuario = await BuscarAsync(usuarioId);
        (await userManager.SetLockoutEndDateAsync(usuario, DateTimeOffset.MaxValue)).LancarSeFalhou();
    }

    public async Task DesbloquearAsync(int usuarioId)
    {
        var usuario = await BuscarAsync(usuarioId);
        (await userManager.SetLockoutEndDateAsync(usuario, null)).LancarSeFalhou();
        (await userManager.ResetAccessFailedCountAsync(usuario)).LancarSeFalhou();
    }

    public async Task AlterarSenhaAsync(int usuarioId, string senhaAtual, string novaSenha)
    {
        if (string.IsNullOrWhiteSpace(senhaAtual) || string.IsNullOrWhiteSpace(novaSenha))
            throw new DomainException("Informe a senha atual e a nova senha.");

        var usuario = await BuscarAsync(usuarioId);
        (await userManager.ChangePasswordAsync(usuario, senhaAtual, novaSenha)).LancarSeFalhou();
    }

    private async Task<IdentityUser<int>> CriarUsuarioAsync(string email, string senha, string papel)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            throw new DomainException("E-mail e senha são obrigatórios.");

        email = email.Trim();
        var usuario = new IdentityUser<int> { UserName = email, Email = email };
        (await userManager.CreateAsync(usuario, senha)).LancarSeFalhou();
        (await userManager.AddToRoleAsync(usuario, papel)).LancarSeFalhou();
        return usuario;
    }

    private async Task<IdentityUser<int>> BuscarAsync(int usuarioId) =>
        await userManager.FindByIdAsync(usuarioId.ToString())
            ?? throw new NaoEncontradoException("Usuário não encontrado.");
}
