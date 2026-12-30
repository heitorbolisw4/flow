using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace api.Service;

public record TokenGerado(string AccessToken, DateTime ExpiraEm);

public class TokenService(UserManager<IdentityUser<int>> userManager, IOptions<JwtSettings> options)
{
    private readonly JwtSettings _jwt = options.Value;

    public async Task<TokenGerado> GerarAsync(IdentityUser<int> usuario)
    {
        var papeis = await userManager.GetRolesAsync(usuario);

        // Nomes curtos (sub, email, role): o JwtBearer está com MapInboundClaims = false,
        // então eles chegam do mesmo jeito em HttpContext.User.
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        claims.AddRange(papeis.Select(papel => new Claim("role", papel)));

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var expiraEm = DateTime.UtcNow.AddMinutes(_jwt.ExpiracaoMinutos);

        var descritor = new SecurityTokenDescriptor
        {
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Subject = new ClaimsIdentity(claims),
            Expires = expiraEm,
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256),
        };

        var token = new JsonWebTokenHandler().CreateToken(descritor);
        return new TokenGerado(token, expiraEm);
    }
}
