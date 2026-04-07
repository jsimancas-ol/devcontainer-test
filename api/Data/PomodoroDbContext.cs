using Microsoft.EntityFrameworkCore;
using Pomodoro.Api.Models;

namespace Pomodoro.Api.Data;

public class PomodoroDbContext(DbContextOptions<PomodoroDbContext> options)
    : DbContext(options)
{
    public DbSet<PomodoroTask> Tasks => Set<PomodoroTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PomodoroTask>(entity =>
        {
            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);
        });
    }
}
