var builder = WebApplication.CreateBuilder(args);

// Tambahkan ini
builder.Services.AddControllers();

var app = builder.Build();

// Tambahkan ini
app.MapControllers();

app.Run();