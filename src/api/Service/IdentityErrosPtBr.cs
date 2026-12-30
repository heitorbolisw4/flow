using Microsoft.AspNetCore.Identity;

namespace api.Service;

// Mensagens do Identity em português (RNF-09).
public class IdentityErrosPtBr : IdentityErrorDescriber
{
    public override IdentityError PasswordTooShort(int length) =>
        Erro(nameof(PasswordTooShort), $"A senha deve ter pelo menos {length} caracteres.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Erro(nameof(PasswordRequiresNonAlphanumeric), "A senha deve ter pelo menos um símbolo.");

    public override IdentityError PasswordRequiresDigit() =>
        Erro(nameof(PasswordRequiresDigit), "A senha deve ter pelo menos um número.");

    public override IdentityError PasswordRequiresLower() =>
        Erro(nameof(PasswordRequiresLower), "A senha deve ter pelo menos uma letra minúscula.");

    public override IdentityError PasswordRequiresUpper() =>
        Erro(nameof(PasswordRequiresUpper), "A senha deve ter pelo menos uma letra maiúscula.");

    public override IdentityError PasswordMismatch() =>
        Erro(nameof(PasswordMismatch), "Senha atual incorreta.");

    public override IdentityError InvalidEmail(string? email) =>
        Erro(nameof(InvalidEmail), "E-mail inválido.");

    // O UserName é o próprio e-mail, então a mensagem fala de e-mail.
    public override IdentityError InvalidUserName(string? userName) =>
        Erro(nameof(InvalidUserName), "E-mail inválido.");

    public override IdentityError DuplicateEmail(string email) =>
        Erro(nameof(DuplicateEmail), "Já existe um usuário com este e-mail.");

    public override IdentityError DuplicateUserName(string userName) =>
        Erro(nameof(DuplicateUserName), "Já existe um usuário com este e-mail.");

    public override IdentityError UserAlreadyInRole(string role) =>
        Erro(nameof(UserAlreadyInRole), $"O usuário já tem o papel {role}.");

    public override IdentityError ConcurrencyFailure() =>
        Erro(nameof(ConcurrencyFailure), "O usuário foi alterado por outra requisição. Tente de novo.");

    private static IdentityError Erro(string codigo, string descricao) =>
        new() { Code = codigo, Description = descricao };
}
