using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;                 // para Database.MigrateAsync()
using Serilog;
using Zairo.Application.Abstractions.Support;
using Zairo.Infrastructure;
using Zairo.Infrastructure.Auth;
using Zairo.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity.UI.Services;
using Zairo.Web.Services;

var builder = WebApplication.CreateBuilder(args);


// Serilog desde configuración
builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));

// MVC + I18N (completo después)
builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
})
.AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnSignedIn = async ctx =>
    {
        try
        {
            var userIdStr = ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userIdStr)) return;

            var userId = Guid.Parse(userIdStr);

            // Usamos el contenedor de la request
            var sp = ctx.HttpContext.RequestServices;
            var notifyWrite = sp.GetRequiredService<INotificationWriteRepository>();

            await notifyWrite.AddAsync(new Zairo.Application.Entities.Support.Notification
            {
                Id = Guid.NewGuid(),
                UsuarioId = userId,
                Tipo = "Login",
                Mensaje = "Inicio de sesión exitoso.",
                Link = "/",
                Fecha = DateTimeOffset.UtcNow,
                Estado = Zairo.Application.Entities.Support.NotificationState.Pendiente
            });

            await notifyWrite.SaveChangesAsync();
        }
        catch
        {
            // no romper el login si falla la notificación
        }
    };
});
// 👉 Páginas de Identity (UI Razor por defecto)
builder.Services.AddRazorPages();

// Infraestructura (ya la tienes)
builder.Services.AddInfrastructure(builder.Configuration);
// 👉 Servicio de correo para Identity (forgot password, etc.)
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();
// Application layer (MediatR v13)
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<Zairo.Application.AssemblyMarker>();
});
builder.Services.AddValidatorsFromAssembly(typeof(Zairo.Application.AssemblyMarker).Assembly);
builder.Services.AddAutoMapper(typeof(Zairo.Application.AssemblyMarker).Assembly);

// Infrastructure (PostgreSQL + servicios base)
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// === Migraciones + Seed (AHORA sí existe 'app') ===
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ZairoDbContext>();
    await db.Database.MigrateAsync();

    // Seed de datos de dominio (si lo tienes)
    await DbSeeder.SeedAsync(db);
    //Seed de Categorias Tickets
    await SupportSeeder.SeedAsync(db);
    // 👉 Seed de Identity (roles + admin)
    await IdentitySeeder.SeedAsync(app.Services);
}

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

await app.RunAsync();

