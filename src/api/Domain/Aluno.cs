using System.Text.RegularExpressions;
using api.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace api.Domain;

public partial class Aluno
{
    public const int ObservacoesMaxLength = 500;
    public const int IdadeMaxima = 120;
    private Aluno(string telefone, string? observcoes, DateOnly dataNascimento)
    {
        Telefone = telefone;
        Observcoes = observcoes;
        DataNascimento = dataNascimento;
    }


    public int Id { get; private set; }
    public string Telefone { get; private set; } = null!;
    public string? Observcoes { get; private set; }
    public DateOnly DataNascimento { get; private set; }
    public bool Ativo { get; private set; } = true;
    public int UserId { get; private set; }
    public IdentityUser<int> User { get; private set; } = null!;

    public static Aluno Criar( string telefone, string observacoes, DateOnly dataNascimento)
    {
        var tel = NormalizarTelefone(telefone);
        var obs = NormalizarObservacoes(observacoes);
        ValidarDataNascimento(dataNascimento);
        return new Aluno(tel, obs, dataNascimento);
    }
    private static string NormalizarTelefone(string telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
            throw new DomainException("O Telefone é Obrigatorio");

        var digits = NonDigits().Replace(telefone, "");

        if (digits.Length is not (10 or 11))
            throw new DomainException("O Telefone do aluno deve ter DDD + número (10 ou 11 digitos)");

        return digits;
    }

    private static string? NormalizarObservacoes(string? observacoes)
    {
        if (string.IsNullOrWhiteSpace(observacoes))
            return null;

        if (observacoes.Length > ObservacoesMaxLength)
            throw new DomainException($"Observação excede o tamanho maximo de {ObservacoesMaxLength}");
        return observacoes.Trim();
    }
    private static void ValidarDataNascimento(DateOnly dataNascimento)
    {
        if (dataNascimento > DateOnly.FromDateTime(DateTime.Now))
            throw new DomainException("Deve informar uma Data de Nascimento válida!");
    }


    [GeneratedRegex(@"\D")]
    private static partial Regex NonDigits();
}
