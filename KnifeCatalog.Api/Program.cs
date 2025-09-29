// Program.cs — SharkKnives API (Render + Neon)
// .NET 8 / ASP.NET Core Minimal Hosting

using KnifeCatalog.Api.Data;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

// ?? Ajuste o namespace abaixo se o seu estiver diferente
// (ex.: KnifeCatalog.Api.Data para o KnifeContext)

var builder = WebApplication.CreateBuilder(args);

// ==========================
// 1) CONNECTION STRING
// ==========================
var cs =
    Environment.GetEnvironmentVariable("DEFAULT_CONNECTION") // Render/produção
    ?? builder.Configuration.GetConnectionString("DefaultConnection") // appsettings*.json (local)
    ?? throw new InvalidOperationException(
        "Connection string não encontrada. Defina a variável de ambiente DEFAULT_CONNECTION no Render ou configure ConnectionStrings:DefaultConnection no appsettings."
    );

// ==========================
// 2) SERVICES
// ==========================
builder.Services.AddDbContext<KnifeContext>(opt =>
{
    // Postgres (Neon)
    opt.UseNpgsql(cs);
});

// (opcional) aumentar limite para multipart/form-data (se futuramente usar upload)
builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50MB
});

builder.Services.AddControllers().AddJsonOptions(o =>
{
    // JSON camelCase (id, nome, fotoUrl1...)
    o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SharkKnives API",
        Version = "v1",
        Description = "API de cadastro de facas (3 imagens + referência)"
    });
});

// **CORS** — libere somente os domínios necessários
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(
        "https://www.sharkknives.com.br",
        "https://sharkknives.netlify.app",
        "http://localhost:5173",  // vite/SPA local
        "http://localhost:5500"   // live server
    )
    .AllowAnyHeader()
    .AllowAnyMethod()
));

// ==========================
// 3) APP
// ==========================
var app = builder.Build();

// Swagger em DEV e PROD (útil para testar no Render)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SharkKnives API v1");
});

// **Auto-migrate**: cria/atualiza o schema no Postgres ao subir
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<KnifeContext>();
    db.Database.Migrate();
}

// HTTPS + arquivos estáticos (se você servir alguma coisa do wwwroot)
app.UseHttpsRedirection();
app.UseStaticFiles();

// CORS
app.UseCors();

// Controllers
app.MapControllers();

// Healthcheck simples
app.MapGet("/health", () => Results.Ok("OK")).WithName("Health");

// Inicia
app.Run();
