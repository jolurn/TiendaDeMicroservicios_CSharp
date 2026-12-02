using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Reflection;
using System.Text;
using Tienda.Carrito.Core.Interfaces;
using Tienda.Carrito.Infr.Data; // Tu nuevo DbContext
using Tienda.Carrito.Infr.Repositories;
using Tienda.Carrito.Infr.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configuración de Swagger con seguridad JWT
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Carrito de Compras", // 👈 Título del microservicio
        Version = "v1",
        Description = "Gestión del carrito de compras y comunicación con el Catálogo"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Ingresa 'Bearer' [espacio] y luego tu token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

// 1. AGREGAR EL DBCONTEXT DEL CARRITO
builder.Services.AddDbContext<CarritoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================================================================
// [D] DEPENDENCY INVERSION PRINCIPLE (DIP)
// =========================================================================
// Inyección de dependencias propias del Carrito
builder.Services.AddScoped<ICarritoRepository, CarritoRepository>();
builder.Services.AddScoped<ICarritoService, CarritoService>();

// 👇 ¡LA MAGIA DE LOS MICROSERVICIOS! 👇
// Registramos el HttpClient para llamar a la API de Catálogo
builder.Services.AddHttpClient<ICatalogoService, CatalogoService>(client =>
{
    // ⚠️ IMPORTANTE: Cambia este puerto por el puerto real donde se ejecuta tu Tienda.Catalogo.API
    // Puedes verlo en las propiedades del proyecto Catalogo -> Depuración -> Puertos de la aplicación
    client.BaseAddress = new Uri("https://localhost:7145/");
});

// Configuración de Autenticación JWT (Idéntica al Catálogo)
// Esto permite que el token generado por el Catálogo sea válido aquí.
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Middleware Global de Errores
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionHandlerPathFeature?.Error != null)
        {
            var errorResponse = new
            {
                Message = "Ocurrió un error en el servidor.",
                Detail = exceptionHandlerPathFeature.Error.Message,
                HoraUTC = DateTime.UtcNow
            };
            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    });
});

// Aplicar migraciones automáticas al iniciar (Para crear la BD del Carrito)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CarritoDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.DocumentTitle = "Docs · Carrito API"; // 👈 Título de la pestaña
    });
}

app.UseHttpsRedirection();

// Orden del pipeline de seguridad
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
