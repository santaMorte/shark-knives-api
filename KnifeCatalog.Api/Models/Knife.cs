namespace KnifeCatalog.Api.Models
{
    public class Knife
    {
        public int Id { get; set; }

        public string Modelo { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;

        public string? Camadas { get; set; }
        public string? Pegada { get; set; }
        public string? Cabo { get; set; }
        public string? Dimensoes { get; set; }
        public string? Referencia { get; set; }
        public string? Obs { get; set; }

        // caminhos/URLs públicos das imagens
        public string? Foto1 { get; set; }
        public string? Foto2 { get; set; }
        public string? Foto3 { get; set; }




        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
