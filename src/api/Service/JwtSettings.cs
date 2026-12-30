namespace api.Service;

// Espelha a seção "Jwt" da configuração.
// Issuer, Audience e ExpiracaoMinutos vêm do appsettings.json;
// Key vem do user-secrets (dev) ou da variável de ambiente Jwt__Key (docker).
public class JwtSettings
{
    public const string Secao = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int ExpiracaoMinutos { get; set; } = 60;
}
