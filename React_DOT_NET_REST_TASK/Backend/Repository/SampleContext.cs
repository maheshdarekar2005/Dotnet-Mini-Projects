using Microsoft.EntityFrameworkCore;

public class SampleContext : DbContext
{
    public SampleContext(DbContextOptions<SampleContext> options) : base(options)
    {
        
    }
    public DbSet<Book>Books{get;set;}
    public DbSet<Author>Authors{get;set;}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
        .HasOne<Author>()
        .WithMany()
        .HasForeignKey(x=>x.AuthorId)
        .OnDelete(DeleteBehavior.Cascade);
        base.OnModelCreating(modelBuilder);
    }
}