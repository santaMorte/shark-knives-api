using System.IO.Compression;
using System.Text.Json;

using KnifeCatalog.Api.Data;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KnifeCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExportController : ControllerBase
    {
        private readonly KnifeContext _ctx;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public ExportController(KnifeContext ctx, IWebHostEnvironment env, IConfiguration config)
        {
            _ctx = ctx;
            _env = env;
            _config = config;
        }

        // --- Proteção opcional por token ---
        // Se você definir a variável de ambiente EXPORT_TOKEN,
        // o endpoint exige o token via query (?token=...) ou header X-Export-Token
        private bool IsAuthorized()
        {
            var must = _config["EXPORT_TOKEN"];
            if (string.IsNullOrWhiteSpace(must)) return true; // sem token -> livre (bom para testes)
            var q = Request.Query["token"].ToString();
            var h = Request.Headers["X-Export-Token"].ToString();
            return must.Equals(q ?? h, StringComparison.Ordinal);
        }

        [HttpGet("json")]
        public async Task<IActionResult> JsonExport()
        {
            if (!IsAuthorized()) return Unauthorized("Missing/invalid token.");

            var list = await _ctx.Knives.AsNoTracking()
                                        .OrderBy(k => k.Id)
                                        .ToListAsync();
            // retorna JSON com os dados
            return Ok(list);
        }

        [HttpGet("zip")]
        public async Task<IActionResult> ZipExport()
        {
            if (!IsAuthorized()) return Unauthorized("Missing/invalid token.");

            var knives = await _ctx.Knives.AsNoTracking()
                                          .OrderBy(k => k.Id)
                                          .ToListAsync();

            using var mem = new MemoryStream();
            using (var zip = new ZipArchive(mem, ZipArchiveMode.Create, true))
            {
                // 1) JSON
                var json = JsonSerializer.Serialize(knives, new JsonSerializerOptions { WriteIndented = true });
                var jsonEntry = zip.CreateEntry("knives.json", CompressionLevel.Fastest);
                await using (var w = new StreamWriter(jsonEntry.Open()))
                    await w.WriteAsync(json);

                // 2) Imagens (se existirem)
                var webroot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                foreach (var k in knives)
                {
                    foreach (var rel in new[] { k.Foto1, k.Foto2, k.Foto3 })
                    {
                        if (string.IsNullOrWhiteSpace(rel)) continue;
                        var relSafe = rel.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                        var full = Path.Combine(webroot, relSafe);
                        if (!System.IO.File.Exists(full)) continue;

                        var imgEntry = zip.CreateEntry(relSafe, CompressionLevel.Fastest);
                        await using var src = System.IO.File.OpenRead(full);
                        await using var dst = imgEntry.Open();
                        await src.CopyToAsync(dst);
                    }
                }
            }

            mem.Position = 0;
            var fileName = $"backup_{DateTime.UtcNow:yyyyMMddHHmmss}.zip";
            return File(mem.ToArray(), "application/zip", fileName);
        }

        [HttpGet("health")]
        public IActionResult Health() => Ok("ok");
    }
}
