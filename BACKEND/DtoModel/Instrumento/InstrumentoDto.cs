namespace DtoModel.Instrumento
{
    public class InstrumentoDto
    {
        public int Id { get; set; }
        public int IdTipo { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Modelo { get; set; }
        public string? Material { get; set; }
        public string? Marca { get; set; }
        public decimal? Precio { get; set; }
        public int UserCreate { get; set; }
        public int? UserUpdate { get; set; }
        public DateTime? DateCreated { get; set; }
        public DateTime? DateUpdate { get; set; }
    }
}