using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class ApproDbContext : DbContext
    {
        public DbSet<Approvisionnement> Approvisionnements { get; set; } = null!;
        public DbSet<Article> Articles { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Approvisionnement
            modelBuilder.Entity<Approvisionnement>()
                .ToTable("approvisionnements");

            modelBuilder.Entity<Approvisionnement>()
                .HasKey(d => d.Id);

            modelBuilder.Entity<Approvisionnement>()
                .Property(d => d.Reference)
                .IsRequired()
                .HasMaxLength(100);

            // Article
            modelBuilder.Entity<Article>()
                .ToTable("articles");

            modelBuilder.Entity<Article>()
                .HasKey(a => a.Id);

            modelBuilder.Entity<Article>()
                .Property(a => a.NomArticle)
                .IsRequired()
                .HasMaxLength(100);

            // Relation Approvisionnement → Articles (1-n)
            modelBuilder.Entity<Approvisionnement>()
                .HasMany(a => a.Articles)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "Server=localhost;Port=3306;Database=appro_c#;User=root;Password=;",
                new MySqlServerVersion(new Version(5, 7, 39))
            );
        }
    }
}
