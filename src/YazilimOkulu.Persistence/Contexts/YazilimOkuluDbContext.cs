using Microsoft.EntityFrameworkCore;
using YazilimOkulu.Domain.Entities;

namespace YazilimOkulu.Persistence.Contexts;

public class YazilimOkuluDbContext : DbContext
{
    public YazilimOkuluDbContext(DbContextOptions<YazilimOkuluDbContext> options) : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(YazilimOkuluDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
