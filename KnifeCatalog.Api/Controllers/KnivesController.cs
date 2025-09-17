using KnifeCatalog.Api.Data;
using KnifeCatalog.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KnifeCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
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

        // DTO para bind do multipart/form-data
        public class KnifeCreateDto
        {
            public string Modelo { get; set; } = string.Empty;
            public string Material { get; set; } = string.Empty;
            public string? Camadas { get; set; }
            public string? Pegada { get; set; }
            public string? Cabo { get; set; }
            public string? Dimensoes { get; set; }
            public string? Obs { get; set; }

            public IFormFile? Foto1 { get; set; }
            public IFormFile? Foto2 { get; set; }
        }

        // POST: /api/knives  (multipart/form-data)
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<Knife>> Create([FromForm] KnifeCreateDto dto)
        {
            var knife = new Knife
            {
                Modelo = dto.Modelo,
                Material = dto.Material,
                Camadas = dto.Camadas,
                Pegada = dto.Pegada,
                Cabo = dto.Cabo,
                Dimensoes = dto.Dimensoes,
                Obs = dto.Obs
            };

            knife.Foto1 = await SaveFile(dto.Foto1);
            knife.Foto2 = await SaveFile(dto.Foto2);

            _ctx.Knives.Add(knife);
            await _ctx.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = knife.Id }, knife);
        }

        private async Task<string?> SaveFile(IFormFile? file)
        {
            if (file is null || file.Length == 0) return null;

            var webroot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploads = Path.Combine(webroot, "uploads");
            Directory.CreateDirectory(uploads);

            var name = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            var full = Path.Combine(uploads, name);
            using var fs = System.IO.File.Create(full);
            await file.CopyToAsync(fs);

            // retorna caminho público
            return $"/uploads/{name}";
        }


        // DTO para atualização (todos os campos opcionais)
        public class KnifeUpdateDto
        {
            public string? Modelo { get; set; }
            public string? Material { get; set; }
            public string? Camadas { get; set; }
            public string? Pegada { get; set; }
            public string? Cabo { get; set; }
            public string? Dimensoes { get; set; }
            public string? Obs { get; set; }

            public IFormFile? Foto1 { get; set; }
            public IFormFile? Foto2 { get; set; }
        }

        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<Knife>> Update(int id, [FromForm] KnifeUpdateDto dto)
        {
            var k = await _ctx.Knives.FindAsync(id);
            if (k is null) return NotFound();

            if (dto.Modelo != null) k.Modelo = dto.Modelo;
            if (dto.Material != null) k.Material = dto.Material;
            if (dto.Camadas != null) k.Camadas = dto.Camadas;
            if (dto.Pegada != null) k.Pegada = dto.Pegada;
            if (dto.Cabo != null) k.Cabo = dto.Cabo;
            if (dto.Dimensoes != null) k.Dimensoes = dto.Dimensoes;
            if (dto.Obs != null) k.Obs = dto.Obs;

            if (dto.Foto1 != null)
            {
                var new1 = await SaveFile(dto.Foto1);
                DeleteFileIfExists(k.Foto1);
                k.Foto1 = new1;
            }
            if (dto.Foto2 != null)
            {
                var new2 = await SaveFile(dto.Foto2);
                DeleteFileIfExists(k.Foto2);
                k.Foto2 = new2;
            }

            await _ctx.SaveChangesAsync();
            return Ok(k);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var k = await _ctx.Knives.FindAsync(id);
            if (k is null) return NotFound();

            DeleteFileIfExists(k.Foto1);
            DeleteFileIfExists(k.Foto2);

            _ctx.Knives.Remove(k);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        private void DeleteFileIfExists(string? relPath)
        {
            if (string.IsNullOrWhiteSpace(relPath)) return;
            try
            {
                var root = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var full = Path.Combine(root, relPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(full)) System.IO.File.Delete(full);
            }
            catch { /* se falhar, ignora */ }
        }



    }
}
