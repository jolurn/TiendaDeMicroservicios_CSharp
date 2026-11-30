using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore; // <-- Asegúrate de tener este using
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Reflection;
using System.Text;
using Tienda.Catalogo.Core.Interfaces;
using Tienda.Catalogo.Infr.Data; // <-- Para reconocer el CatalogoDbContext
using Tienda.Catalogo.Infr.Repositories;
using Tienda.Catalogo.Infr.Services; // <-- Para AuthService

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configuración de Swagger con seguridad JWT (Sesión 1)
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Carrito de Compras",
        Version = "v1",
        Description = "Gestión de catálogo, carrito, pagos y autenticación con JWT"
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

    // 👇 Leer los comentarios XML
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

// 1. AGREGAR EL DBCONTEXT (¡Esto es lo que faltaba!)
builder.Services.AddDbContext<CatalogoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================================================================
// [D] DEPENDENCY INVERSION PRINCIPLE (DIP)
// Le decimos al contenedor: "Cuando alguien pida la interfaz, dale la clase real".
// Así, los controladores y servicios nunca hacen 'new', solo piden interfaces.
// =========================================================================
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRolRepository, RolRepository>();
// Si tienes CategoriasController, también necesitarás:
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
// Y asegúrate de tener los de productos:
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();

// Configuración de Autenticación JWT (Sesión 1)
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
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware Global de Errores (Sesión 9)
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

// Aplicar migraciones automáticas al iniciar
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CatalogoDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    // Personalizar el título de la pestaña del navegador
    app.UseSwaggerUI(c =>
    {
        c.DocumentTitle = "Docs · Carrito API";
    });
}

app.UseHttpsRedirection();

// 👇 EL ORDEN DEL PIPELINE DE SEGURIDAD ES VITAL 👇
// 1. Verifica QUIÉN eres (Lee el Token)
app.UseAuthentication();
// 2. Verifica QUÉ puedes hacer (Valida el Rol)
app.UseAuthorization();

app.MapControllers();
app.Run();