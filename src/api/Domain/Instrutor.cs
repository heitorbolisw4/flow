using System.Text.RegularExpressions;
using api.Domain.Enum;
using api.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace api.Domain;

public partial class Instrutor
{
    public const int NomeMaxLength = 80;
    private Instrutor(int userId, string nome, string telefone, Especialidade especialidade)
    {
        UserId = userId;
        Nome = nome;
        Telefone = telefone;
        Especialidade = especialidade;
    }


    public int Id { get; private set; }
    public string Nome { get; private set; } = null!;
    public string Telefone { get; private set; } = null!;
    public Especialidade Especialidade { get; private set; }
    public bool Ativo { get; private set; } = true;
    public int UserId { get; private set; }
    public IdentityUser<int> User { get; private set; } = null!;

    public static Instrutor Criar(int userId, string nome, string telefone, Especialidade especialidade)
    {
        ValidarUsuario(userId);
        var nomeNormalizado = NormalizarNome(nome);
        var tel = NormalizadorTelefone.Normalizar(telefone);
        ValidarEspecialidade(especialidade);
        return new Instrutor(userId, nomeNormalizado, tel, especialidade);
    }

    public void AlterarNome(string nome) => Nome = NormalizarNome(nome);

    public void AlterarTelefone(string telefone) => Telefone = NormalizadorTelefone.Normalizar(telefone);

    public void AlterarEspecialidade(Especialidade especialidade)
    {
        ValidarEspecialidade(especialidade);
        Especialidade = especialidade;
    }

    public void Ativar() => Ativo = true;

    public void Inativar() => Ativo = false;

    private static void ValidarUsuario(int userId)
    {
        if (userId <= 0)
            throw new DomainException("O usuário do instrutor é obrigatório.");
    }

    private static string NormalizarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome do instrutor é obrigatório.");

        nome = nome.Trim();
        if (nome.Length > NomeMaxLength)
            throw new DomainException($"Nome excede o tamanho maximo de {NomeMaxLength}");
        return nome;
    }

    private static void ValidarEspecialidade(Especialidade especialidade)
    {
        if (!System.Enum.IsDefined(especialidade))
            throw new DomainException("Especialidade inválida.");
    }

}
