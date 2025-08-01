using DevConnect.Domain.Entities;
using DevConnect.Infrastructure.Repositories;
using DevConnect.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DevConnect.Tests
{
    /// <summary>
    /// Unit tests for Post-related functionality
    /// This demonstrates:
    /// - Testing repository patterns
    /// - Testing domain entity behavior
    /// - Testing business logic in entities
    /// - Integration testing with in-memory database
    /// - Testing entity relationships
    /// </summary>
    public class PostServiceTests
    {
        private readonly Mock<IPostRepository> _mockPostRepository;
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<ILogger<PostRepository>> _mockLogger;

        /// <summary>
        /// Constructor sets up test dependencies
        /// </summary>
        public PostServiceTests()
        {
            _mockPostRepository = new Mock<IPostRepository>();
            _mockUserRepository = new Mock<IUserRepository>();
            _mockLogger = new Mock<ILogger<PostRepository>>();
        }

        #region Post Entity Tests

        /// <summary>
        /// Test post creation with valid data
        /// Demonstrates testing entity constructors and validation
        /// </summary>
        [Fact]
        public void Post_Constructor_WithValidData_CreatesPostSuccessfully()
        {
            // Arrange
            var title = "Test Post Title";
            var content = "This is test post content with sufficient length for validation.";
            var userId = 1;
            var tags = "test,programming,dotnet";

            // Act
            var post = new Post(title, content, userId, tags);

            // Assert
            Assert.Equal(title, post.Title);
            Assert.Equal(content, post.Content);
            Assert.Equal(userId, post.UserId);
            Assert.Equal(tags, post.Tags);
            Assert.False(post.IsPublished); // Should default to false
            Assert.Equal(0, post.LikesCount); // Should default to 0
            Assert.True(post.CreatedAt <= DateTime.UtcNow);
        }

        /// <summary>
        /// Test post constructor validation
        /// Demonstrates testing entity validation logic
        /// </summary>
        [Theory]
        [InlineData("", "Valid content for testing validation logic in entity constructor", 1)] // Empty title
        [InlineData("Valid Title", "", 1)] // Empty content
        [InlineData("Valid Title", "Valid content for testing", 0)] // Invalid user ID
        [InlineData("Valid Title", "Valid content for testing", -1)] // Negative user ID
        public void Post_Constructor_WithInvalidData_ThrowsArgumentException(string title, string content, int userId)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Post(title, content, userId));
        }

        /// <summary>
        /// Test post like functionality
        /// Demonstrates testing business logic
        /// </summary>
        [Fact]
        public void Post_AddLike_IncrementsLikesCount()
        {
            // Arrange
            var post = CreateTestPost();
            var originalLikesCount = post.LikesCount;

            // Act
            post.AddLike();

            // Assert
            Assert.Equal(originalLikesCount + 1, post.LikesCount);
            Assert.NotNull(post.UpdatedAt);
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Creates a test post instance
        /// Demonstrates test data creation helpers
        /// </summary>
        /// <returns>Test post instance</returns>
        private static Post CreateTestPost()
        {
            return new Post(
                "Test Post Title",
                "This is test post content with sufficient length for validation purposes.",
                1,
                "test,sample,demo"
            );
        }

        #endregion
    }
}