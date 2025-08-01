using DevConnect.Domain.Entities;
using DevConnect.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevConnect.Persistence.Configurations
{
    /// <summary>
    /// Entity Framework Core configuration for User entity
    /// This demonstrates:
    /// - IEntityTypeConfiguration pattern for clean configuration
    /// - Fluent API for entity mapping
    /// - Property constraints and validations
    /// - Index creation for performance
    /// - Value conversions for enums
    /// </summary>
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        /// <summary>
        /// Configures the User entity using Fluent API
        /// This method is called by EF Core during model creation
        /// </summary>
        /// <param name="builder">Entity type builder for User</param>
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Table configuration
            builder.ToTable("Users");

            // Primary Key
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id)
                .ValueGeneratedOnAdd(); // Auto-increment

            // Name property configuration
            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("User's display name");

            // Email property configuration
            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255)
                .HasComment("User's email address (unique)");

            // Bio property configuration
            builder.Property(u => u.Bio)
                .HasMaxLength(500)
                .HasComment("User's biography/description");

            // Role property configuration with enum conversion
            builder.Property(u => u.Role)
                .IsRequired()
                .HasConversion<string>() // Store enum as string in database
                .HasMaxLength(20)
                .HasComment("User's role in the system");

            // Alternatively, you can use explicit conversion:
            // builder.Property(u => u.Role)
            //     .HasConversion(
            //         v => v.ToString(),
            //         v => (UserRole)Enum.Parse(typeof(UserRole), v));

            // CreatedAt property configuration
            builder.Property(u => u.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Timestamp when user was created");

            // UpdatedAt property configuration
            builder.Property(u => u.UpdatedAt)
                .HasColumnType("datetime2")
                .HasComment("Timestamp when user was last updated");

            // IsActive property configuration
            builder.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true)
                .HasComment("Whether the user account is active");

            // Unique constraints
            builder.HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("IX_Users_Email_Unique")
                .HasFilter("Email IS NOT NULL"); // Partial index for SQL Server

            // Performance indexes
            builder.HasIndex(u => u.Role)
                .HasDatabaseName("IX_Users_Role")
                .HasFilter("Role IS NOT NULL");

            builder.HasIndex(u => u.IsActive)
                .HasDatabaseName("IX_Users_IsActive");

            builder.HasIndex(u => u.CreatedAt)
                .HasDatabaseName("IX_Users_CreatedAt");

            // Composite index for common queries
            builder.HasIndex(u => new { u.IsActive, u.Role, u.CreatedAt })
                .HasDatabaseName("IX_Users_Active_Role_Created");

            // Configure navigation properties
            // Users can have many Posts (one-to-many relationship)
            builder.HasMany(u => u.Posts)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Posts_Users_UserId");

            // Configure private setters - EF Core can access private properties
            // This is automatically handled by EF Core for properties with private setters

            // Additional constraints and validations can be added here
            // For example, check constraints (SQL Server):
            builder.HasCheckConstraint(
                "CK_Users_Email_Format", 
                "Email LIKE '%_@_%._%'");

            builder.HasCheckConstraint(
                "CK_Users_Name_Length", 
                "LEN(TRIM(Name)) >= 2");

            // Configure the Posts collection to be loaded lazily
            builder.Navigation(u => u.Posts)
                .UsePropertyAccessMode(PropertyAccessMode.Property);

            // Set up any value comparers if needed for complex types
            // builder.Property(u => u.SomeComplexProperty)
            //     .HasConversion(...);

            // Configure any owned types if you had them
            // builder.OwnsOne(u => u.Address, addressBuilder => { ... });
        }
    }

    /// <summary>
    /// Extension class for additional User entity configuration helpers
    /// Demonstrates extension methods for configuration reuse
    /// </summary>
    public static class UserConfigurationExtensions
    {
        /// <summary>
        /// Configures standard audit fields for entities
        /// This could be reused across multiple entity configurations
        /// </summary>
        /// <typeparam name="T">Entity type</typeparam>
        /// <param name="builder">Entity type builder</param>
        /// <returns>Entity type builder for fluent chaining</returns>
        public static EntityTypeBuilder<T> ConfigureAuditFields<T>(this EntityTypeBuilder<T> builder) 
            where T : class
        {
            // This is a helper method that could be used across multiple entities
            // if they all had similar audit fields
            
            builder.Property("CreatedAt")
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property("UpdatedAt")
                .HasColumnType("datetime2");

            builder.HasIndex("CreatedAt")
                .HasDatabaseName($"IX_{typeof(T).Name}_CreatedAt");

            return builder;
        }

        /// <summary>
        /// Configures soft delete functionality
        /// Demonstrates reusable configuration patterns
        /// </summary>
        /// <typeparam name="T">Entity type</typeparam>
        /// <param name="builder">Entity type builder</param>
        /// <returns>Entity type builder for fluent chaining</returns>
        public static EntityTypeBuilder<T> ConfigureSoftDelete<T>(this EntityTypeBuilder<T> builder) 
            where T : class
        {
            builder.Property("IsDeleted")
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property("DeletedAt")
                .HasColumnType("datetime2");

            // Global query filter to exclude soft-deleted items
            // builder.HasQueryFilter(e => !EF.Property<bool>(e, "IsDeleted"));

            builder.HasIndex("IsDeleted")
                .HasDatabaseName($"IX_{typeof(T).Name}_IsDeleted");

            return builder;
        }
    }
}