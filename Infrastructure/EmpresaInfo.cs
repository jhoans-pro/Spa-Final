namespace Spa.Infrastructure
{
    /// <summary>
    /// Datos del proveedor que deben figurar en la Hoja de Reclamación.
    /// Se pueden configurar en appsettings.json → "Empresa": { "RazonSocial", "Ruc", "Direccion" }.
    /// </summary>
    public class EmpresaInfo
    {
        public string RazonSocial { get; init; } = "Spa Manos de Paz";
        public string? Ruc { get; init; }
        public string Direccion { get; init; } = "Av. Angamos Oeste 840 - Miraflores, Lima";

        public static EmpresaInfo Desde(IConfiguration config) => new()
        {
            RazonSocial = string.IsNullOrWhiteSpace(config["Empresa:RazonSocial"]) ? "Spa Manos de Paz" : config["Empresa:RazonSocial"]!,
            Ruc = string.IsNullOrWhiteSpace(config["Empresa:Ruc"]) ? null : config["Empresa:Ruc"],
            Direccion = string.IsNullOrWhiteSpace(config["Empresa:Direccion"]) ? "Av. Angamos Oeste 840 - Miraflores, Lima" : config["Empresa:Direccion"]!
        };
    }
}
