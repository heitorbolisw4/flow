using System.Text.RegularExpressions;
using api.Domain.Enum;
using api.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace api.Domain;

public partial class Instrutor
{
    private Instrutor(int userId, string telefone, Especialidade especialidade)
    {
        UserId = userId;
        Telefone = telefone;
        Especialidade = especialidade;
    }


    public int Id { get; private set; }
    public string Telefone { get; private set; } = null!;
    public Especialidade Especialidade { get; private set; }
    public bool Ativo { get; private set; } = true;
    public int UserId { get; private set; }
    public IdentityUser<int> User { get; private set; } = null!;

    public static Instrutor Criar(int userId, string telefone, Especialidade especialidade)
    {
        ValidarUsuario(userId);
        var tel = NormalizarTelefone(telefone);
        ValidarEspecialidade(especialidade);
        return new Instrutor(userId, tel, especialidade);
    }

    public void AlterarTelefone(string telefone) => Telefone = NormalizarTelefone(telefone);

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

    private static string NormalizarTelefone(string telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
            throw new DomainException("O Telefone é Obrigatorio");

        var digits = NonDigits().Replace(telefone, "");
        if (!digits.All(char.IsAsciiDigit))
            throw new DomainException("O telefone deve conter apenas digitos");


        if (digits.Length is 12 or 13 && digits.StartsWith("55"))
            digits = digits[2..];


        if( digits.Length is not (10 or 11))
            throw new DomainException("O telefone deve ter DDD + numero ( 10 ou 11 dígitos)");


        return digits;
    }

    private static void ValidarEspecialidade(Especialidade especialidade)
    {
        if (!System.Enum.IsDefined(especialidade))
            throw new DomainException("Especialidade inválida.");
    }

    [GeneratedRegex(@"[\s().+-]")]
    private static partial Regex NonDigits();
}
