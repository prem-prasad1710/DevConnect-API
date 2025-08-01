using System.ComponentModel.DataAnnotations;

namespace DevConnect.Domain.Entities
{
    /// <summary>
    /// Post entity representing a social media post in DevConnect
    /// This demonstrates:
    /// - Entity relationships (many-to-one with User)
    /// - Content management
    /// - Timestamp tracking
    /// - Validation attributes
    /// </summary>
    public class Post
    {
        /// <summary>
        /// Primary key - demonstrates auto-incrementing integer ID
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Post title - demonstrates required string properties
        /// </summary>
        [Required]
        [StringLength(200, MinimumLength = 5)]
        public string Title { get; private set; } = string.Empty;

        /// <summary>
        /// Post content - demonstrates larger text fields
        /// </summary>
        [Required]
        [StringLength(5000, MinimumLength = 10)]
        public string Content { get; private set; } = string.Empty;

        /// <summary>
        /// Foreign key to User - demonstrates relationships
        /// </summary>
        [Required]
        public int UserId { get; private set; }

        /// <summary>
        /// Navigation property to User - demonstrates many-to-one relationship
        /// </summary>
        public virtual User User { get; private set; } = null!;

        /// <summary>
        /// Post creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime? UpdatedAt { get; private set; }

        /// <summary>
        /// Whether the post is published (vs draft)
        /// </summary>
        public bool IsPublished { get; private set; } = false;

        /// <summary>
        /// Number of likes - demonstrates computed/tracked values
        /// </summary>
        public int LikesCount { get; private set; } = 0;

        /// <summary>
        /// Tags associated with the post - demonstrates collections
        /// </summary>
        public string? Tags { get; private set; }

        /// <summary>
        /// Private parameterless constructor for Entity Framework
        /// </summary>
        private Post() { }

        /// <summary>
        /// Public constructor for creating new posts
        /// Demonstrates constructor-based creation with required parameters
        /// </summary>
        /// <param name="title">Post title</param>
        /// <param name="content">Post content</param>
        /// <param name="userId">ID of the user creating the post</param>
        /// <param name="tags">Optional comma-separated tags</param>
        public Post(string title, string content, int userId, string? tags = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty", nameof(title));
            
            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Content cannot be empty", nameof(content));

            if (userId <= 0)
                throw new ArgumentException("UserId must be positive", nameof(userId));

            Title = title.Trim();
            Content = content.Trim();
            UserId = userId;
            Tags = tags?.Trim();
            CreatedAt = DateTime.UtcNow;
            IsPublished = false;
        }

        /// <summary>
        /// Updates the post content
        /// Demonstrates entity update methods
        /// </summary>
        /// <param name="title">New title</param>
        /// <param name="content">New content</param>
        /// <param name="tags">New tags</param>
        public void UpdateContent(string title, string content, string? tags = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty", nameof(title));
            
            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Content cannot be empty", nameof(content));

            Title = title.Trim();
            Content = content.Trim();
            Tags = tags?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Publishes the post
        /// Demonstrates state management
        /// </summary>
        public void Publish()
        {
            IsPublished = true;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Unpublishes the post (makes it draft)
        /// </summary>
        public void Unpublish()
        {
            IsPublished = false;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Increments the likes count
        /// Demonstrates simple business logic
        /// </summary>
        public void AddLike()
        {
            LikesCount++;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Decrements the likes count (minimum 0)
        /// Demonstrates validation in business logic
        /// </summary>
        public void RemoveLike()
        {
            if (LikesCount > 0)
            {
                LikesCount--;
                UpdatedAt = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// Gets the post summary (first 100 characters)
        /// Demonstrates computed properties/methods
        /// </summary>
        /// <returns>Truncated content for preview</returns>
        public string GetSummary()
        {
            if (Content.Length <= 100)
                return Content;
            
            return Content.Substring(0, 97) + "...";
        }

        /// <summary>
        /// Gets tags as a list
        /// Demonstrates string manipulation and collections
        /// </summary>
        /// <returns>List of individual tags</returns>
        public List<string> GetTagsList()
        {
            if (string.IsNullOrWhiteSpace(Tags))
                return new List<string>();

            return Tags.Split(',')
                      .Select(tag => tag.Trim())
                      .Where(tag => !string.IsNullOrEmpty(tag))
                      .ToList();
        }
    }
}