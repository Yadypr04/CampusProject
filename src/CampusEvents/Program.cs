using CampusEvents.Data;
using Microsoft.EntityFrameworkCore;

// Registro de servicios.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

// Inyecta el reloj del sistema en el código que depende de la hora.
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

var app = builder.Build();

// Configura el procesamiento de solicitudes HTTP.

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Define las rutas de la aplicación.

app.MapStaticAssets();
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}")
	.WithStaticAssets();

if (app.Environment.IsDevelopment())
{
	using var scope = app.Services.CreateScope();
	var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
	var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();
	await DbInitializer.SeedAsync(context, timeProvider);
}

app.Run();

// Permite iniciar la aplicación desde las pruebas HTTP.
public partial class Program { }
