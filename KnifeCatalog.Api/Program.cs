using KnifeCatalog.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

// SQLite no wwwroot (vai ficar no disco persistente do Render)
builder.Services.AddDbContext<KnifeContext>(opt =>
    opt.UseSqlite("Data Source=wwwroot/knives.db"));

// (opcional) aumentar limite de upload
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 50 * 1024 * 1024);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS: libera seu Netlify
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowWeb", p => p
        .WithOrigins("https://sharkknives.netlify.app",
                     "http://127.0.0.1:5500", "http://localhost:5500")
        .AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// cria o DB se não existir (simples). Se usa migrations, troque por db.Database.Migrate();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<KnifeContext>();
    db.Database.EnsureCreated();
}

// Swagger em prod se tiver a variável EnableSwagger=true
var enableSwagger = app.Configuration.GetValue<bool>("EnableSwagger");
if (app.Environment.IsDevelopment() || enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(); // /swagger
}

app.UseStaticFiles();     // serve /uploads
app.UseHttpsRedirection();
app.UseCors("AllowWeb");
app.MapControllers();
app.Run();
