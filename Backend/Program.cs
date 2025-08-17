using CrackBolfer.Backend.Hubs;
using CrackBolfer.Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Adicionar serviços
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddSingleton<RemoteControlService>();
builder.Services.AddSingleton<ClientManagerService>();

var app = builder.Build();

// Configurar pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors("AllowAll");
app.UseStaticFiles();
app.UseRouting();

app.MapControllers();
app.MapHub<RemoteControlHub>("/remotecontrol");
app.MapFallbackToFile("index.html");

// Iniciar serviços
var clientManager = app.Services.GetRequiredService<ClientManagerService>();
clientManager.Start();

Console.WriteLine("Servidor CrackBolfer iniciado!");
Console.WriteLine("Acesse: http://localhost:5000");

app.Run();
