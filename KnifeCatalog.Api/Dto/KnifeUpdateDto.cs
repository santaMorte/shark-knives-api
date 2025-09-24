namespace KnifeCatalog.Api.Dto
{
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

        // <- fotos OPCIONAIS no update
        public IFormFile? Foto1 { get; set; }
        public IFormFile? Foto2 { get; set; }
        public IFormFile? Foto3 { get; set; }

    }
}
