using Microsoft.EntityFrameworkCore;
using SimpleWebApi.Data;
using SimpleWebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers
builder.Services.AddControllers();

// PostgreSQL + EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// DI for service
builder.Services.AddScoped<IStudentService, StudentService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger only in dev (you can keep it, it won't conflict with frontend)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

// ✅ Add these two lines:
app.UseDefaultFiles();   // serves index.html by default
app.UseStaticFiles();    // enables wwwroot

app.UseAuthorization();

app.MapControllers();

app.Run();
