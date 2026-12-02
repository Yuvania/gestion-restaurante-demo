using System.Reflection;
using System.Text.Json.Serialization;
using GestionRestaurante.Datos;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Interfaces;
using GestionRestaurante.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

const string PoliticaCorsFrontend = "FrontendLocal";

var builder = WebApplication.CreateBuilder(args);

// Controladores: los enumerados viajan como texto ("Pendiente", "Disponible"...) y los
// errores de validación se devuelven con un título en español.
builder.Services
    .AddControllers()
    .AddJsonOptions(opciones => opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(opciones =>
    {
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            var problema = new ValidationProblemDetails(contexto.ModelState)
            {
                Title = "La solicitud contiene datos inválidos.",
                Status = StatusCodes.Status400BadRequest,
                Instance = contexto.HttpContext.Request.Path,
            };
            return new BadRequestObjectResult(problema);
        };
    });

// Base de datos SQLite. La cadena se resuelve al crear el contexto para que las pruebas
// puedan reemplazarla por configuración.
builder.Services.AddDbContext<ContextoRestaurante>((proveedor, opciones) =>
{
    var configuracion = proveedor.GetRequiredService<IConfiguration>();
    var entorno = proveedor.GetRequiredService<IHostEnvironment>();
    opciones.UseSqlite(ConfiguracionBaseDatos.ObtenerCadenaConexion(configuracion, entorno.ContentRootPath));
});

// Inyección de dependencias de los servicios de cada módulo.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ICategoriaServicio, CategoriaServicio>();
builder.Services.AddScoped<IProductoServicio, ProductoServicio>();
builder.Services.AddScoped<IClienteServicio, ClienteServicio>();
builder.Services.AddScoped<IMesaServicio, MesaServicio>();
builder.Services.AddScoped<IPedidoServicio, PedidoServicio>();
builder.Services.AddScoped<IReporteServicio, ReporteServicio>();

// Manejo centralizado de excepciones.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorExcepcionGlobal>();

// Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.SwaggerDoc("v1", new()
    {
        Title = "API Gestión de Restaurante",
        Version = "v1",
        Description = "API del sistema ficticio de gestión de restaurante. Los importes se expresan en céntimos de colón (₡1 = 100).",
    });

    var archivoXml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(archivoXml))
    {
        opciones.IncludeXmlComments(archivoXml);
    }
});

// CORS para el frontend local (Vite).
var listaOrigenPermitido = builder.Configuration.GetSection("Cors:OrigenesPermitidos").Get<string[]>()
    ?? new[] { "http://localhost:5173" };
builder.Services.AddCors(opciones => opciones.AddPolicy(PoliticaCorsFrontend, politica => politica
    .WithOrigins(listaOrigenPermitido)
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI(opciones =>
{
    opciones.SwaggerEndpoint("/swagger/v1/swagger.json", "Gestión de Restaurante v1");
    opciones.DocumentTitle = "API Gestión de Restaurante";
});

app.UseCors(PoliticaCorsFrontend);

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

await InicializadorBaseDatos.InicializarAsync(app.Services);

app.Run();

/// <summary>Clase parcial expuesta para las pruebas de integración (WebApplicationFactory).</summary>
public partial class Program;
