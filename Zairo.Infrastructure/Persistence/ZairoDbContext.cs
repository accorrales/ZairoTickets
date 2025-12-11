using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Zairo.Application.Entities.Events;
using Zairo.Application.Entities.Support;
using Zairo.Infrastructure.Auth;

namespace Zairo.Infrastructure.Persistence;

public class ZairoDbContext : IdentityDbContext<ZairoUser, ZairoRole, Guid>
{
    public ZairoDbContext(DbContextOptions<ZairoDbContext> options) : base(options) { }

    // DbSets de tu dominio
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<TicketTier> TicketTiers => Set<TicketTier>();
    public DbSet<Sla> Slas => Set<Sla>();
    public DbSet<SupportCategory> SupportCategories => Set<SupportCategory>();
    public DbSet<SupportTag> SupportTags => Set<SupportTag>();
    public DbSet<TechSpecialty> TechSpecialties => Set<TechSpecialty>();
    public DbSet<UserSpecialty> UserSpecialties => Set<UserSpecialty>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<SupportTicketHistory> SupportTicketHistory => Set<SupportTicketHistory>();
    public DbSet<SupportTicketAttachment> SupportTicketAttachments => Set<SupportTicketAttachment>();
    public DbSet<SupportTicketAssignment> SupportTicketAssignments => Set<SupportTicketAssignment>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<SupportTicketRating> SupportTicketRatings => Set<SupportTicketRating>();
    public DbSet<Entrada> Entradas => Set<Entrada>();
    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);
        mb.ApplyConfigurationsFromAssembly(typeof(ZairoDbContext).Assembly);

        // --- Rating ---
        mb.Entity<SupportTicketRating>(eb =>
        {
            eb.ToTable("SupportTicketRatings");
            eb.HasKey(x => x.Id);
            eb.Property(x => x.Puntaje).IsRequired();
            eb.Property(x => x.Comentario).HasMaxLength(1000);

            eb.HasOne(x => x.Ticket)
              .WithOne(t => t.Valoracion)
              .HasForeignKey<SupportTicketRating>(x => x.TicketId)
              .OnDelete(DeleteBehavior.Cascade);

            eb.HasCheckConstraint("CK_Rating_Puntaje_Range", "\"Puntaje\" >= 1 AND \"Puntaje\" <= 5");
        });

        // --- SLA ---
        mb.Entity<Sla>(cfg =>
        {
            cfg.HasKey(s => s.Id);
            cfg.Property(s => s.HorasRespuesta).IsRequired();
            cfg.Property(s => s.HorasResolucion).IsRequired();
            cfg.Property(s => s.Activo).HasDefaultValue(true);
        });

        // --- SupportCategory (SLA opcional) ---
        mb.Entity<SupportCategory>(cfg =>
        {
            cfg.HasKey(c => c.Id);
            cfg.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
            cfg.Property(c => c.Descripcion).HasMaxLength(500);
            cfg.Property(c => c.Activo).HasDefaultValue(true);

            cfg.HasOne(c => c.Sla)
               .WithMany()
               .HasForeignKey(c => c.SlaId)
               .IsRequired(false)                 // <- explícito opcional
               .OnDelete(DeleteBehavior.SetNull);  // <- si borran SLA, deja la categoría viva
        });

        // --- SupportTicket → Category (restringe borrado) ---
        mb.Entity<SupportTicket>(cfg =>
        {
            cfg.HasOne(t => t.Categoria)
               .WithMany()
               .HasForeignKey(t => t.CategoriaId)
               .OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<Entrada>(cfg =>
        {
            cfg.ToTable("Entradas");
            cfg.HasKey(e => e.Id);

            cfg.Property(e => e.Codigo)
               .HasMaxLength(64)
               .IsRequired();

            cfg.HasOne(e => e.Evento)
               .WithMany()
               .HasForeignKey(e => e.EventoId);

            cfg.HasOne(e => e.Tier)
               .WithMany()
               .HasForeignKey(e => e.TierId);
        });
    }
}
