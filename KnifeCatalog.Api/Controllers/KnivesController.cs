using KnifeCatalog.Api.Data;
using KnifeCatalog.Api.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KnifeCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class KnivesController : ControllerBase
    {
        private readonly KnifeContext _ctx;
        private readonly IWebHostEnvironment _env;

        public KnivesController(KnifeContext ctx, IWebHostEnvironment env)
        {
            _ctx = ctx;
            _env = env;
        }

        // GET: /api/knives
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Knife>>> GetAll()
            => await _ctx.Knives.OrderByDescending(k => k.Id).ToListAsync();

        // GET: /api/knives/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Knife>> GetById(int id)
        {
            var k = await _ctx.Knives.FindAsync(id);
            return k is null ? NotFound() : Ok(k);
        }

        // ==========================
        // CREATE
        // ==========================
        public class KnifeCreateDto
        {
            public string? Modelo { get; set; }
            public string? Material { get; set; }
            public string? Camadas { get; set; }
            public string? Pegada { get; set; }
            public string? Cabo { get; set; }
            public string? Dimensoes { get; set; }
            public string? Referencia { get; set; }
            public string? Obs { get; set; }

            // No UPDATE as fotos são opcionais
            public IFormFile? Foto1 { get; set; }
            public IFormFile? Foto2 { get; set; }
            public IFormFile? Foto3 { get; set; }
        }

        // POST: /api/knives  (multipart/form-data)
        [HttpPost]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<ActionResult<Knife>> Create([FromForm] KnifeCreateDto dto)
        {
            if (dto.Foto1 is null || dto.Foto2 is null || dto.Foto3 is null)
                return BadRequest("Envie as tres imagens (foto1, foto2 e foto3).");

            var knife = new Knife
            {
                Modelo = dto.Modelo?.Trim() ?? string.Empty,
                Material = dto.Material?.Trim() ?? string.Empty,
                Camadas = dto.Camadas?.Trim(),
                Pegada = dto.Pegada?.Trim(),
                Cabo = dto.Cabo?.Trim(),
                Dimensoes = dto.Dimensoes?.Trim(),
                Referencia = dto.Referencia?.Trim(),
                Obs = dto.Obs?.Trim()
            };

            knife.Foto1 = await SaveFileAsync(dto.Foto1);
            knife.Foto2 = await SaveFileAsync(dto.Foto2);
            knife.Foto3 = await SaveFileAsync(dto.Foto3);


            _ctx.Knives.Add(knife);
            await _ctx.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = knife.Id }, knife);
        }

        // ==========================
        // UPDATE (PUT e POST para compat mobile)
        // ==========================
        public class KnifeUpdateDto
        {
            public string? Modelo { get; set; }
            public string? Material { get; set; }
            public string? Camadas { get; set; }
            public string? Pegada { get; set; }
            public string? Cabo { get; set; }
            public string? Dimensoes { get; set; }
            public string? Referencia { get; set; }
            public string? Obs { get; set; }

            // No UPDATE as fotos são opcionais
            public IFormFile? Foto1 { get; set; }
            public IFormFile? Foto2 { get; set; }
            public IFormFile? Foto3 { get; set; }

        }

        // Aceita PUT e POST em /api/knives/{id}
        [HttpPut("{id:int}")]
        [HttpPost("{id:int}")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<ActionResult<Knife>> Update(int id, [FromForm] KnifeUpdateDto dto)
        {
            var k = await _ctx.Knives.FindAsync(id);
            if (k is null) return NotFound();

            // Campos de texto: atualiza só se veio valor (mantém o antigo se nulo ou vazio)
            if (!string.IsNullOrWhiteSpace(dto.Modelo)) k.Modelo = dto.Modelo.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Material)) k.Material = dto.Material.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Camadas)) k.Camadas = dto.Camadas.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Pegada)) k.Pegada = dto.Pegada.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Cabo)) k.Cabo = dto.Cabo.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Dimensoes)) k.Dimensoes = dto.Dimensoes.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Referencia)) k.Referencia = dto.Referencia.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Obs)) k.Obs = dto.Obs.Trim();

            // Fotos: se NÃO vier arquivo, mantém a antiga
            if (dto.Foto1 is not null && dto.Foto1.Length > 0)
            {
                var new1 = await SaveFileAsync(dto.Foto1);
                DeleteFileIfExists(k.Foto1);
                k.Foto1 = new1;
            }
            if (dto.Foto2 is not null && dto.Foto2.Length > 0)
            {
                var new2 = await SaveFileAsync(dto.Foto2);
                DeleteFileIfExists(k.Foto2);
                k.Foto2 = new2;
            }
            if (dto.Foto3 is not null && dto.Foto3.Length > 0)
            {
                var new3 = await SaveFileAsync(dto.Foto3);
                DeleteFileIfExists(k.Foto3);
                k.Foto3 = new3;
            }
            await _ctx.SaveChangesAsync();
            return Ok(k);
        }

        // ==========================
        // DELETE
        // ==========================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var k = await _ctx.Knives.FindAsync(id);
            if (k is null) return NotFound();

            DeleteFileIfExists(k.Foto1);
            DeleteFileIfExists(k.Foto2);
            DeleteFileIfExists(k.Foto3);


            _ctx.Knives.Remove(k);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        // --------------------------
        // Helpers
        // --------------------------
        private async Task<string> SaveFileAsync(IFormFile file)
        {
            // Garante webroot/uploads
            var webroot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploads = Path.Combine(webroot, "uploads");
            Directory.CreateDirectory(uploads);

            var ext = Path.GetExtension(file.FileName);
            var name = $"{Guid.NewGuid():N}{ext}".ToLowerInvariant();
            var full = Path.Combine(uploads, name);

            using (var fs = System.IO.File.Create(full))
                await file.CopyToAsync(fs);

            // caminho público
            return $"/uploads/{name}";
        }

        private void DeleteFileIfExists(string? relPath)
        {
            if (string.IsNullOrWhiteSpace(relPath)) return;

            try
            {
                var webroot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var full = Path.Combine(
                    webroot,
                    relPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
                );

                if (System.IO.File.Exists(full))
                    System.IO.File.Delete(full);
            }
            catch
            {
                // silencioso
            }
        }
    }
}
