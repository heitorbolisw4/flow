using api.Domain;
using Microsoft.AspNetCore.Authorization;

namespace api.Service;

// Quem pode o quê. Ver RN-03 em doc/Regras.md.
public static class Politicas
{
    // Financeiro, planos e usuários.
    public const string SomenteAdmin = "SomenteAdmin";

    // Agenda, alunos e presença: Admin + Instrutor.
    public const string Equipe = "Equipe";

    public static void Configurar(AuthorizationOptions options)
    {
        options.AddPolicy(SomenteAdmin, p => p.RequireRole(Papeis.Admin));
        options.AddPolicy(Equipe, p => p.RequireRole(Papeis.Admin, Papeis.Instrutor));

        // Endpoint sem policy exige login. Para abrir, só com AllowAnonymous explícito.
        options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    }
}
