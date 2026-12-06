using Microsoft.EntityFrameworkCore;

namespace FnafhsSchoolNews.Api.Shared.Infrastructure.Persistence;

public sealed class ModuleRow
{
    public string Scope { get; set; } = "";
    public Guid Id { get; set; }
    public string Json { get; set; } = "";
    public long Version { get; set; }
}
public sealed class ModuleClaim
{
    public string Scope { get; set; } = "";
    public Guid Member { get; set; }
    public Guid DocumentId { get; set; }
}
public sealed class ModuleDbContext(DbContextOptions<ModuleDbContext> options) : DbContext(options)
{
    public DbSet<ModuleRow> Documents => Set<ModuleRow>();
    public DbSet<ModuleClaim> Claims => Set<ModuleClaim>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var row = modelBuilder.Entity<ModuleRow>();
        row.ToTable("school_news_module_documents", "public");
        row.HasKey(d => new { d.Scope, d.Id });
        row.Property(d => d.Scope).HasColumnName("scope");
        row.Property(d => d.Id).HasColumnName("id");
        row.Property(d => d.Json).HasColumnName("payload").HasColumnType("jsonb");
        row.Property(d => d.Version).HasColumnName("version").IsConcurrencyToken();
        var claim = modelBuilder.Entity<ModuleClaim>();
        claim.ToTable("school_news_module_claims", "public");
        claim.HasKey(c => new { c.Scope, c.Member });
        claim.Property(c => c.Scope).HasColumnName("scope");
        claim.Property(c => c.Member).HasColumnName("member_id");
        claim.Property(c => c.DocumentId).HasColumnName("document_id");
        claim.HasOne<ModuleRow>().WithMany().HasForeignKey(c => new { c.Scope, Id = c.DocumentId }).OnDelete(DeleteBehavior.Cascade);
    }
}
