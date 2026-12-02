using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Spa.Data;
using Spa.Interfaces;
using Spa.Services;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// ── Cultura fija (es-PE con punto decimal) ───────────────────────────────────
// Evita que "160.50" se lea como 16050 cuando Windows está en un idioma que usa coma decimal.
var cultura = (CultureInfo)CultureInfo.GetCultureInfo("es-PE").Clone();
cultura.NumberFormat.NumberDecimalSeparator = ".";
cultura.NumberFormat.NumberGroupSeparator = ",";
cultura.NumberFormat.CurrencyDecimalSeparator = ".";
cultura.NumberFormat.CurrencyGroupSeparator = ",";
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

// ── Servicios ────────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

builder.Services.AddScoped<ICitaService, CitaService>();
builder.Services.AddScoped<ICalculadorDescuento, DescuentoVIP>();
builder.Services.AddScoped<INotificador, NotificadorConsola>();
builder.Services.AddScoped<IPromocionService, PromocionService>();
builder.Services.AddScoped<CatalogoService>();
builder.Services.AddScoped<DisponibilidadService>();
builder.Services.AddSingleton<PasswordService>();
builder.Services.AddSingleton<LimitadorIntentos>();

// Desactiva automáticamente las promociones vencidas (al iniciar y cada hora)
builder.Services.AddHostedService<PromocionVigenciaWorker>();

// Versión de MySQL fija: antes se usaba ServerVersion.AutoDetect, que abría una
// conexión extra a la BD en CADA request solo para preguntar la versión.
var connectionString = builder.Configuration.GetConnectionString("SpaConnection");
var versionMySql = builder.Configuration["MySqlVersion"] ?? "8.0.36";

builder.Services.AddDbContext<SpaDbContext>(options =>
{
    options.UseMySql(connectionString, new MySqlServerVersion(Version.Parse(versionMySql)));
});

// Sesión para login de clientes y administradores
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.Name = ".ManosDePaz.Sesion";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

var app = builder.Build();

// ── Pipeline ─────────────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Páginas amigables para 404, 403, etc.
app.UseStatusCodePagesWithReExecute("/Home/Error", "?codigo={0}");

app.UseHttpsRedirection();

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura },
    RequestCultureProviders = new List<IRequestCultureProvider>() // siempre es-PE
});

// Sirve también las imágenes subidas en tiempo de ejecución (wwwroot/images/promociones),
// que MapStaticAssets no conoce porque no existían al compilar.
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // debe ir antes de UseAuthorization
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Bienvenida}/{id?}")
    .WithStaticAssets();

app.Run();

// Necesario para las pruebas de integración (WebApplicationFactory<Program>)
public partial class Program { }
