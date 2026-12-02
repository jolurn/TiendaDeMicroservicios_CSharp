var builder = WebApplication.CreateBuilder(args);

// 1. Habilitar YARP y leer configuración desde appsettings.json
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// 2. Mapear el proxy
app.MapReverseProxy();

app.Run();