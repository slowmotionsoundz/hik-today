using HIKToday.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Pitch> Pitches => Set<Pitch>();
    public DbSet<ClubEvent> Events => Set<ClubEvent>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ClubEvent>()
            .HasOne(e => e.Team)
            .WithMany(t => t.Events)
            .HasForeignKey(e => e.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ClubEvent>()
            .HasOne(e => e.Pitch)
            .WithMany(p => p.Events)
            .HasForeignKey(e => e.PitchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Attendance>()
            .HasOne(a => a.ClubEvent)
            .WithMany(e => e.Attendances)
            .HasForeignKey(a => a.ClubEventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Attendance>()
            .HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
