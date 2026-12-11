
namespace FTELMarket;
using FTELMarket.Infrastructure;
using Microsoft.EntityFrameworkCore;
public partial class Program
{
 private static void Main(string[] args)
 {
 var builder = WebApplication.CreateBuilder(args);
 builder.Services.AddControllers();
 builder.Services.AddDbContext<FtelMarketDbContext>(options =>
options.UseNpgsql(
builder.Configuration.GetConnectionString("FtelMarket")));
 builder.Services.AddOpenApi();
 // CORS : on autorise UNIQUEMENT l'origine du front
 builder.Services.AddCors(options =>
 {
 options.AddPolicy("Frontend", policy =>
 policy.WithOrigins("http://localhost:3000","http://127.0.0.1:3000")
 .AllowAnyHeader()
 .AllowAnyMethod());
 });
 var app = builder.Build();
 if (app.Environment.IsDevelopment())
 {
 app.MapOpenApi();
 }
 // app.UseHttpsRedirection(); // désactivé pour le TP (voir l'encadré)
 app.UseCors("Frontend"); // AVANT MapControllers
 app.UseAuthorization();
 app.MapControllers();
 app.Run();
 }
}
