using DevConnect.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DevConnect.Domain.Entities
{
    /// <summary>
    /// User entity representing a user in the DevConnect social platform
    /// This demonstrates:
    /// - Entity design patterns
    /// - Data annotations for validation
    /// - Navigation properties for relationships
    /// - Encapsulation with private setters
    /// </summary>
    public class User
    {
        /// <summary>
        /// Primary key - demonstrates auto-incrementing integer ID
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// User's display name - demonstrates string properties with validation
        /// </summary>
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// User's email address - demonstrates email validation and uniqueness
        /// </summary>
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; private set; } = string.Empty;

        /// <summary>
        /// User's biography - demonstrates optional text fields
        /// </summary>
        [StringLength(500)]
        public string? Bio { get; private set; }

        /// <summary>
        /// User's role - demonstrates enum usage
        /// </summary>
        [Required]
        public UserRole Role { get; private set; } = UserRole.User;

        /// <summary>
        /// Account creation timestamp - demonstrates DateTime usage
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Last update timestamp - demonstrates nullable DateTime
        /// </summary>
        public DateTime? UpdatedAt { get; private set; }

        /// <summary>
        /// Whether the user account is active - demonstrates boolean properties
        /// </summary>
        public bool IsActive { get; private set; } = true;

        /// <summary>
        /// Navigation property - demonstrates one-to-many relationships
        /// A user can have many posts
        /// </summary>
        public virtual ICollection<Post> Posts { get; private set; } = new List<Post>();

        /// <summary>
        /// Private parameterless constructor for Entity Framework
        /// Demonstrates EF Core requirements
        /// </summary>
        private User() { }

        /// <summary>
        /// Public constructor for creating new users
        /// Demonstrates constructor-based entity creation with validation
        /// </summary>
        /// <param name="name">User's display name</param>
        /// <param name="email">User's email address</param>
        /// <param name="bio">Optional user biography</param>
        /// <param name="role">User's role (defaults to User)</param>
        public User(string name, string email, string? bio = null, UserRole role = UserRole.User)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));
            
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty", nameof(email));

            Name = name.Trim();
            Email = email.Trim().ToLowerInvariant();
            Bio = bio?.Trim();
            Role = role;
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }

        /// <summary>
        /// Updates user information
        /// Demonstrates method-based entity updates with validation
        /// </summary>
        /// <param name="name">New name</param>
        /// <param name="email">New email address</param>
        /// <param name="bio">New biography</param>
        public void UpdateProfile(string name, string email, string? bio = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));
            
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty", nameof(email));

            Name = name.Trim();
            Email = email.Trim().ToLowerInvariant();
            Bio = bio?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes user role
        /// Demonstrates role management
        /// </summary>
        /// <param name="newRole">New role to assign</param>
        public void ChangeRole(UserRole newRole)
        {
            Role = newRole;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Deactivates the user account
        /// Demonstrates soft delete pattern
        /// </summary>
        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Reactivates the user account
        /// Demonstrates account reactivation
        /// </summary>
        public void Reactivate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a post to the user's posts collection
        /// Demonstrates collection management
        /// </summary>
        /// <param name="post">Post to add</param>
        public void AddPost(Post post)
        {
            if (post == null)
                throw new ArgumentNullException(nameof(post));

            Posts.Add(post);
        }
    }
}