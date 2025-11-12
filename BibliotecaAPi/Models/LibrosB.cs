namespace BibliotecaAPi.Models
{
    public class LibrosB
    {
        public int Identificador { get; set; }
        public string? Titulo { get; set; }
        public string? Autor { get; set; }
        public string? Editorial { get; set; }
        public int AñoPublicacion { get; set; }
        public string? Genero { get; set; }
        public bool Estado { get; set; }
    }
}
