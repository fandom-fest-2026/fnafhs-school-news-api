using FnafhsSchoolNews.Api.Editorial.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace FnafhsSchoolNews.Api.Editorial.Infrastructure.Persistence;

public sealed class EditorialDbContext(DbContextOptions<EditorialDbContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var article = modelBuilder.Entity<Article>();
        article.ToTable("articles", "public");
        article.HasKey(a => a.Id);
        article.Property(a => a.Id).HasColumnName("id").ValueGeneratedNever();
        article.Property(a => a.AuthorId).HasColumnName("author_id");
        article.Property(a => a.Title).HasColumnName("title");
        article.Property(a => a.Subtitle).HasColumnName("subtitle");
        article.Property(a => a.Content).HasColumnName("content");
        article.Property(a => a.Category).HasColumnName("category");
        article.Property(a => a.DayOfWeek).HasColumnName("day_of_week");
        article.Property(a => a.EditionDate).HasColumnName("edition_date");
        article.Property(a => a.Status).HasColumnName("status");
        article.Property(a => a.CreatedAt).HasColumnName("created_at");
        article.Property(a => a.ImageUrl).HasColumnName("image_url");
        article.Property(a => a.VideoUrl).HasColumnName("video_url");
    }
}
