using System.Text;
using System.Text.Json.Serialization;
using api.Data;
using api.Data.Seed;
using api.Endpoints;
using api.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Botão "Authorize" no Swagger para colar o token.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole aqui o accessToken retornado por POST /auth/login.",
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = [],
    });
});

// Enums em texto no JSON (ex.: "CorrecaoPostural"), como no banco.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ErroHandler>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// ---- JWT ----
var jwtSection = builder.Configuration.GetSection(JwtSettings.Secao);
var jwt = jwtSection.Get<JwtSettings>()
    ?? throw new InvalidOperationException("Seção 'Jwt' não configurada.");

if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
    throw new InvalidOperationException("'Jwt:Key' ausente ou curta demais (mínimo de 32 caracteres).");

builder.Services.Configure<JwtSettings>(jwtSection);
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<UsuarioService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Mantém os nomes curtos das claims (sub, email, role) como estão no token.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = "sub",
            RoleClaimType = "role",
        };
    });

builder.Services.AddAuthorization(Politicas.Configurar);

builder.Services.AddIdentityCore<IdentityUser<int>>(options =>
{
    options.User.RequireUniqueEmail = true;
    // Maiúscula, minúscula, número e símbolo já são exigidos por padrão.
    options.Password.RequiredLength = 8;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
    .AddErrorDescriber<IdentityErrosPtBr>()
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

var app = builder.Build();

// Em dev, cria/atualiza as tabelas na subida. Em produção, a migration roda à parte.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

// Cria os papéis e o admin inicial, se ainda não existirem.
await IdentitySeed.SeedAsync(app.Services);

app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI();
app.MapSwagger();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "Hello World!").AllowAnonymous();
app.MapAuthEndpoints();
app.MapUsuarioEndpoints();

app.Run();
