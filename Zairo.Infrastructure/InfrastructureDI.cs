using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.NetworkInformation;
using Zairo.Application.Abstractions;
using Zairo.Application.Abstractions.Common;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.Abstractions.Support;
using Zairo.Infrastructure.Auth;
using Zairo.Infrastructure.Persistence;
using Zairo.Infrastructure.Persistence.Repositories.Support;
using Zairo.Infrastructure.Repositories;
using Zairo.Infrastructure.Repositories.Support;
using Zairo.Infrastructure.Services.Support;

namespace Zairo.Infrastructure;

public static class InfrastructureDI
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var conn = config.GetConnectionString("DefaultConnection");

        services.AddDbContext<ZairoDbContext>(opt =>
            opt.UseNpgsql(conn, npg => npg.EnableRetryOnFailure())
        );

        services
            .AddIdentityCore<ZairoUser>(opt =>
            {
                opt.User.RequireUniqueEmail = true;
                opt.Password.RequireDigit = true;
                opt.Password.RequireLowercase = true;
                opt.Password.RequireUppercase = false;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequiredLength = 6;
            })
            .AddRoles<ZairoRole>()
            .AddEntityFrameworkStores<ZairoDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders()
            .AddDefaultUI();

        // Servicios base (stubs por ahora)
        services.AddScoped<IDateTime, SystemDateTime>();
        services.AddScoped<IEmailService, MailKitEmailService>();
        services.AddScoped<IQrService, QrCoderService>();
        services.AddScoped<IPaymentService, StripePaymentService>();

        //Repos Evento
        services.AddScoped<IEventoReadRepository, EventoReadRepository>();
        services.AddScoped<IEventoWriteRepository, EventoWriteRepository>();

        // Repos Tiers 
        services.AddScoped<ITierReadRepository, TierReadRepository>();
        services.AddScoped<ITierWriteRepository, TierWriteRepository>();

        // ===== Support repos =====
        services.AddScoped<ISupportCategoryReadRepository, SupportCategoryReadRepository>();
        services.AddScoped<ISpecialtyReadRepository, SpecialtyReadRepository>();
        services.AddScoped<ITicketReadRepository, TicketReadRepository>();
        services.AddScoped<ITicketWriteRepository, TicketWriteRepository>();
        services.AddScoped<INotificationWriteRepository, NotificationWriteRepository>();
        services.AddScoped<ITechDirectory, TechDirectory>();
        services.AddScoped<INotificationReadRepository, NotificationReadRepository>();

        services.AddScoped<IRatingReadRepository, RatingReadRepository>();
        services.AddScoped<IRatingWriteRepository, RatingWriteRepository>();

        services.AddScoped<IQueryDb, QueryDb>();

        services.AddScoped<ISupportCategoryWriteRepository, SupportCategoryWriteRepository>();

        return services;
    }
}

// ---- Implementaciones mínimas (para compilar) ----
internal sealed class SystemDateTime : IDateTime
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

internal sealed class MailKitEmailService : IEmailService
{
    public Task SendAsync(string to, string subject, string htmlBody, byte[]? inlineQr = null, CancellationToken ct = default)
        => Task.CompletedTask;
}

internal sealed class QrCoderService : IQrService
{
    public byte[] GeneratePng(string text, int pixelsPerModule = 10) => Array.Empty<byte>();
}

internal sealed class StripePaymentService : IPaymentService
{
    public Task<string> CreatePaymentIntentAsync(decimal amount, string currency, CancellationToken ct = default)
        => Task.FromResult("pi_dummy");

    public Task<bool> ConfirmAsync(string paymentIntentId, CancellationToken ct = default)
        => Task.FromResult(true);
}
