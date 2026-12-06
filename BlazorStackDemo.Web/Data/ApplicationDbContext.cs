using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BlazorStackDemo.Core.Entities;

namespace BlazorStackDemo.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<TicketNote> TicketNotes => Set<TicketNote>();
    public DbSet<DevelopmentTask> DevelopmentTasks => Set<DevelopmentTask>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<SupportTicket>(entity =>
        {
            entity.HasIndex(ticket => ticket.Reference).IsUnique();
            entity.Property(ticket => ticket.Reference).HasMaxLength(20).IsRequired();
            entity.Property(ticket => ticket.CustomerName).HasMaxLength(120).IsRequired();
            entity.Property(ticket => ticket.Subject).HasMaxLength(160).IsRequired();
            entity.Property(ticket => ticket.Description).HasMaxLength(2000).IsRequired();
            entity.Property(ticket => ticket.Status).HasMaxLength(40).IsRequired();
            entity.Property(ticket => ticket.AssignedTo).HasMaxLength(120).IsRequired();
        });

        builder.Entity<TicketNote>(entity =>
        {
            entity.Property(note => note.Content).HasMaxLength(2000).IsRequired();
            entity.Property(note => note.AddedBy).HasMaxLength(120).IsRequired();
            entity.HasOne(note => note.SupportTicket)
                .WithMany(ticket => ticket.Notes)
                .HasForeignKey(note => note.SupportTicketId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DevelopmentTask>(entity =>
        {
            entity.HasIndex(task => task.Key).IsUnique();
            entity.Property(task => task.Key).HasMaxLength(20).IsRequired();
            entity.Property(task => task.Title).HasMaxLength(160).IsRequired();
            entity.Property(task => task.Project).HasMaxLength(120).IsRequired();
            entity.Property(task => task.Assignee).HasMaxLength(120).IsRequired();
            entity.Property(task => task.Status).HasMaxLength(40).IsRequired();
        });
    }
}
