using Govnoscope.Model.Database.Users;
using Microsoft.EntityFrameworkCore;

namespace Govnoscope.Model.Database;

public sealed class GovnoscopeDbContext(string connectionString) : DbContext
{
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<Enum>()
            .HaveConversion<string>();
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(connectionString);
        optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");

            e.Property(u => u.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();
            e.Property(u => u.ExternalId)
                .HasColumnName("external_id");
            e.Property(u => u.IsActive)
                .HasColumnName("is_active")
                .IsRequired();
            e.Property(u => u.SourceType)
                .HasColumnName("source_type")
                .IsRequired();
            e.Property(u => u.ZodiacSign)
                .HasColumnName("zodiac_sign");
            e.Property(p => p.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
            e.Property(p => p.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            e.HasIndex(p => new
                {
                    p.ExternalId,
                    p.SourceType
                })
                .IsUnique();
        });

        modelBuilder.Entity<UserPredict>(e =>
        {
            e.ToTable("user_predicts");

            e.Property(h => h.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();
            e.Property(h => h.UserId)
                .HasColumnName("user_id")
                .IsRequired();
            e.Property(h => h.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
            e.Property(h => h.CreatedKey)
                .HasColumnName("created_key")
                .IsRequired();
            e.HasDiscriminator<UserPredictType>("user_predict_type")
                .HasValue<UserZodiacPredict>(UserPredictType.Zodiac)
                .HasValue<UserRandomPredict>(UserPredictType.Random);
            
            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(h => h.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserZodiacPredict>(e =>
        {
            e.Property(z => z.ZodiacSign)
                .HasColumnName("zodiac_sign");
            e.Property(z => z.ZodiacPrediction)
                .HasColumnName("zodiac_prediction");

            e.HasIndex(z => new
                {
                    z.UserId,
                    z.ZodiacSign,
                    z.CreatedKey
                })
                .IsUnique();
        });
        
        modelBuilder.Entity<UserRandomPredict>(e =>
        {
            e.Property(z => z.RandomPrediction)
                .HasColumnName("random_prediction");

            e.HasIndex(z => new
                {
                    z.UserId,
                    z.CreatedKey
                })
                .IsUnique();
        });
    }
}