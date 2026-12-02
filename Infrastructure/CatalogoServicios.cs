namespace Spa.Infrastructure
{
    /// <summary>
    /// Relación entre el código (slug) que usa la web y el nombre del servicio en la tabla Servicios.
    /// Los PRECIOS y DURACIONES ya no están aquí ni en JavaScript: se leen siempre de la BD.
    /// </summary>
    public static class CatalogoServicios
    {
        public const string PrefijoPromocion = "promo-db-";

        public static readonly IReadOnlyList<(string Slug, string Nombre, string Imagen)> Servicios = new[]
        {
            ("masaje-relajante",         "Masaje Relajante",            "masaje1.jpg"),
            ("masaje-piedras-calientes", "Masaje de Piedras Calientes", "masaje2.jpg"),
            ("masaje-descontracturante", "Masaje Descontracturante",    "masaje3.png"),
            ("facial-express",           "Facial Express",              "tratamiento1.png"),
            ("facial-profundo",          "Facial Profundo",             "tratamiento2.png"),
            ("facial-rejuvenecedor",     "Facial Rejuvenecedor",        "tratamiento3.png"),
            ("camara-vapor",             "Cámara a Vapor",              "circuito1.png"),
            ("camara-seca",              "Cámara Seca",                 "circuito2.png"),
            ("tina-hidromasaje",         "Tina de Hidromasajes",        "circuito3.png"),
        };

        public static string? NombrePorSlug(string? slug) =>
            Servicios.FirstOrDefault(s => s.Slug == slug).Nombre;

        /// <summary>Máximo de personas por cita (en servicios que se cobran por persona).</summary>
        public const int MaxPersonas = 4;
    }
}
