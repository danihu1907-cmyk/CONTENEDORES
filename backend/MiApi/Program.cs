using Microsoft.EntityFrameworkCore;
using MiApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// Reintentar conexión hasta que Postgres esté listo
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var intentos = 0;
    while (intentos < 10)
    {
        try
        {
            db.Database.EnsureCreated();
            break;
        }
        catch
        {
            intentos++;
            Console.WriteLine($"Esperando PostgreSQL... intento {intentos}");
            Thread.Sleep(3000);
        }
    }
}

app.UseCors("AllowAll");
app.MapControllers();
app.Run();