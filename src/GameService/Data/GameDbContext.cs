using System.ComponentModel;
using GameService.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameService.Data;

public class GameDatabaseContext : DbContext
{
    public GameDatabaseContext(DbContextOptions<GameDatabaseContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

}