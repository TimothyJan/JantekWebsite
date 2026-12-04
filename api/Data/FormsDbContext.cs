using Microsoft.EntityFrameworkCore;

namespace Jantek.FormsApi.Data;

public class FormsDbContext(DbContextOptions<FormsDbContext> options) : DbContext(options)
{
  public DbSet<FormSubmission> FormSubmissions => Set<FormSubmission>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<FormSubmission>(e =>
    {
      e.Property(x => x.FormType).HasMaxLength(20).IsRequired();
      e.Property(x => x.IpAddress).HasMaxLength(64);
      e.Property(x => x.SenderEmail).HasMaxLength(200);
      e.Property(x => x.EmailError).HasMaxLength(1000);
      e.HasIndex(x => x.SubmittedUtc);
    });
  }
}
