using api.Domain;
using Microsoft.AspNetCore.Identity;

namespace api.Data.Seed;

// Roda ao subir a API. Pode rodar várias vezes: só cria o que ainda não existe.
// O admin vem da configuração SeedAdmin:Email / SeedAdmin:Senha
// (user-secrets em dev, SeedAdmin__Email / SeedAdmin__Senha no docker).
// Se não estiverem configurados, o admin não é criado.
public static class IdentitySeed
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var userManager = provider.GetRequiredService<UserManager<IdentityUser<int>>>();
        var config = provider.GetRequiredService<IConfiguration>();
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentitySeed));

        foreach (var papel in Papeis.Todos)
        {
            if (await roleManager.RoleExistsAsync(papel))
                continue;

            Garantir(await roleManager.CreateAsync(new IdentityRole<int>(papel)), $"criar o papel {papel}");
            logger.LogInformation("Papel {Papel} criado.", papel);
        }

        var email = config["SeedAdmin:Email"];
        var senha = config["SeedAdmin:Senha"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
        {
            logger.LogWarning("SeedAdmin:Email/SeedAdmin:Senha não configurados: admin inicial não foi criado.");
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new IdentityUser<int> { UserName = email, Email = email, EmailConfirmed = true };
            Garantir(await userManager.CreateAsync(admin, senha), "criar o admin inicial");
            logger.LogInformation("Admin inicial {Email} criado.", email);
        }

        if (!await userManager.IsInRoleAsync(admin, Papeis.Admin))
            Garantir(await userManager.AddToRoleAsync(admin, Papeis.Admin), "dar o papel Admin ao admin inicial");
    }

    private static void Garantir(IdentityResult resultado, string acao)
    {
        if (!resultado.Succeeded)
            throw new InvalidOperationException(
                $"Falha ao {acao}: {string.Join("; ", resultado.Errors.Select(e => e.Description))}");
    }
}
