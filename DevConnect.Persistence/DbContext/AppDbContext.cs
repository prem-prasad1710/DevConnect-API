using DevConnect.Domain.Entities;
using DevConnect.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DevConnect.Persistence.DbContext
{
    /// <summary>
    /// Application database context using Entity Framework Core
    /// This demonstrates:
    /// - DbContext configuration
    /// - Entity sets (DbSet) definition
    /// - Model configuration through Fluent API
    /// - Database initialization and seeding
    /// - Connection string management
    /// </summary>
    public class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        /// <summary>
        /// Constructor accepting DbContextOptions
        /// Demonstrates dependency injection of DB context options
        /// </summary>
        /// <param name="options">Database context options</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Users entity set
        /// Demonstrates DbSet definition for entities
        /// </summary>
        public DbSet<User> Users { get; set; } = null!;

        /// <summary>
        /// Posts entity set
        /// </summary>
        public DbSet<Post> Posts { get; set; } = null!;

        /// <summary>
        /// Configures the model using Fluent API
        /// This method is called by EF Core to configure the model
        /// Demonstrates model configuration and relationship setup
        /// </summary>
        /// <param name="modelBuilder">Model builder for configuration</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply entity configurations
            // This demonstrates the use of IEntityTypeConfiguration pattern
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            
            // Configure Post entity inline to show alternative approach
            ConfigurePost(modelBuilder);

            // Configure relationships
            ConfigureRelationships(modelBuilder);

            // Seed initial data
            SeedData(modelBuilder);
        }

        /// <summary>
        /// Configures the Post entity using Fluent API
        /// Demonstrates inline entity configuration
        /// </summary>
        /// <param name="modelBuilder">Model builder</param>
        private static void ConfigurePost(ModelBuilder modelBuilder)
        {
            var postEntity = modelBuilder.Entity<Post>();

            // Primary key
            postEntity.HasKey(p => p.Id);

            // Properties configuration
            postEntity.Property(p => p.Title)
                .IsRequired()
                .HasMaxLength(200);

            postEntity.Property(p => p.Content)
                .IsRequired()
                .HasMaxLength(5000);

            postEntity.Property(p => p.Tags)
                .HasMaxLength(1000);

            postEntity.Property(p => p.CreatedAt)
                .IsRequired();

            postEntity.Property(p => p.IsPublished)
                .IsRequired()
                .HasDefaultValue(false);

            postEntity.Property(p => p.LikesCount)
                .IsRequired()
                .HasDefaultValue(0);

            // Indexes for performance
            postEntity.HasIndex(p => p.UserId)
                .HasDatabaseName("IX_Posts_UserId");

            postEntity.HasIndex(p => p.CreatedAt)
                .HasDatabaseName("IX_Posts_CreatedAt");

            postEntity.HasIndex(p => p.IsPublished)
                .HasDatabaseName("IX_Posts_IsPublished");

            // Table name
            postEntity.ToTable("Posts");
        }

        /// <summary>
        /// Configures entity relationships
        /// Demonstrates relationship configuration with Fluent API
        /// </summary>
        /// <param name="modelBuilder">Model builder</param>
        private static void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            // User -> Posts (One-to-Many)
            modelBuilder.Entity<Post>()
                .HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade); // When user is deleted, delete all their posts
        }

        /// <summary>
        /// Seeds initial data into the database
        /// Demonstrates data seeding for development/testing
        /// </summary>
        /// <param name="modelBuilder">Model builder</param>
        private static void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new
                {
                    Id = 1,
                    Name = "John Doe",
                    Email = "john.doe@example.com",
                    Bio = "Software developer passionate about clean code and best practices.",
                    Role = Domain.Enums.UserRole.Admin,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true
                },
                new
                {
                    Id = 2,
                    Name = "Jane Smith",
                    Email = "jane.smith@example.com",
                    Bio = "Full-stack developer with expertise in .NET and React.",
                    Role = Domain.Enums.UserRole.Moderator,
                    CreatedAt = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true
                },
                new
                {
                    Id = 3,
                    Name = "Bob Johnson",
                    Email = "bob.johnson@example.com",
                    Bio = "Learning C# and .NET development. Excited to be part of the community!",
                    Role = Domain.Enums.UserRole.User,
                    CreatedAt = new DateTime(2024, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true
                }
            );

            // Seed Posts
            modelBuilder.Entity<Post>().HasData(
                new
                {
                    Id = 1,
                    Title = "Welcome to DevConnect!",
                    Content = "This is the first post on DevConnect. We're excited to build a community of developers sharing knowledge and experiences. Feel free to introduce yourself and share what you're working on!",
                    UserId = 1,
                    Tags = "welcome,community,introduction",
                    CreatedAt = new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc),
                    IsPublished = true,
                    LikesCount = 5
                },
                new
                {
                    Id = 2,
                    Title = "Getting Started with Entity Framework Core",
                    Content = "Entity Framework Core is a powerful ORM for .NET applications. In this post, I'll share some tips and best practices for setting up EF Core in your projects. Key topics include: DbContext configuration, migrations, and relationship mapping.",
                    UserId = 2,
                    Tags = "entityframework,dotnet,orm,database",
                    CreatedAt = new DateTime(2024, 1, 4, 14, 30, 0, DateTimeKind.Utc),
                    IsPublished = true,
                    LikesCount = 12
                },
                new
                {
                    Id = 3,
                    Title = "My Learning Journey: From Beginner to .NET Developer",
                    Content = "I wanted to share my experience learning .NET development over the past year. It's been challenging but incredibly rewarding. The community has been so helpful, and I've learned so much about clean code, design patterns, and best practices.",
                    UserId = 3,
                    Tags = "learning,journey,beginner,dotnet",
                    CreatedAt = new DateTime(2024, 1, 5, 10, 15, 0, DateTimeKind.Utc),
                    IsPublished = true,
                    LikesCount = 8
                },
                new
                {
                    Id = 4,
                    Title = "Draft: Advanced LINQ Techniques",
                    Content = "This post covers advanced LINQ techniques including custom operators, expression trees, and performance considerations. Still working on this one!",
                    UserId = 2,
                    Tags = "linq,advanced,performance",
                    CreatedAt = new DateTime(2024, 1, 6, 16, 45, 0, DateTimeKind.Utc),
                    IsPublished = false,
                    LikesCount = 0
                }
            );
        }

        /// <summary>
        /// Override SaveChanges to add automatic timestamp updates
        /// Demonstrates EF Core interceptors and automatic property setting
        /// </summary>
        /// <returns>Number of affected rows</returns>
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        /// <summary>
        /// Async version of SaveChanges with timestamp updates
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of affected rows</returns>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Updates timestamps for entities being modified
        /// Demonstrates automatic property management in EF Core
        /// </summary>
        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                // Set UpdatedAt for modified entities
                if (entry.State == EntityState.Modified)
                {
                    if (entry.Entity is User user)
                    {
                        // Use reflection to set private setter
                        var updatedAtProperty = entry.Property(nameof(User.UpdatedAt));
                        updatedAtProperty.CurrentValue = DateTime.UtcNow;
                    }
                    else if (entry.Entity is Post post)
                    {
                        var updatedAtProperty = entry.Property(nameof(Post.UpdatedAt));
                        updatedAtProperty.CurrentValue = DateTime.UtcNow;
                    }
                }

                // CreatedAt is set in entity constructors, so we don't need to set it here
                // But you could add logic here if needed for other scenarios
            }
        }

        /// <summary>
        /// Configures database connection for development
        /// This method demonstrates how to configure the context when not using DI
        /// </summary>
        /// <param name="optionsBuilder">Options builder</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // This method is only called if no options are provided via DI
            // In production, connection string should come from configuration
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=DevConnectDb;Trusted_Connection=true;");
            }
        }
    }
}