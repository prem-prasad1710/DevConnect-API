using DevConnect.Application.DTOs;
using DevConnect.Application.Services;
using DevConnect.Domain.Entities;
using DevConnect.Domain.Enums;
using DevConnect.Infrastructure.Repositories;
using DevConnect.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DevConnect.Tests
{
    /// <summary>
    /// Unit tests for UserService
    /// This demonstrates:
    /// - Unit testing with xUnit
    /// - Mocking with Moq framework
    /// - Testing service layer logic
    /// - Arrange-Act-Assert pattern
    /// - Testing async methods
    /// - Testing different scenarios (success, failure, edge cases)
    /// - Parameterized tests with Theory/InlineData
    /// </summary>
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<ILogger<UserService>> _mockLogger;
        private readonly UserService _userService;

        /// <summary>
        /// Constructor sets up test dependencies
        /// Demonstrates test setup with mocks
        /// </summary>
        public UserServiceTests()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockLogger = new Mock<ILogger<UserService>>();
            _userService = new UserService(_mockUserRepository.Object);
        }

        #region GetUserByIdAsync Tests

        /// <summary>
        /// Test successful user retrieval by ID
        /// Demonstrates basic happy path testing
        /// </summary>
        [Fact]
        public async Task GetUserByIdAsync_WithValidId_ReturnsSuccessResponse()
        {
            // Arrange
            var userId = 1;
            var user = CreateTestUser(userId, "John Doe", "john@example.com");
            
            _mockUserRepository
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.GetUserByIdAsync(userId);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(userId, result.Data.Id);
            Assert.Equal("John Doe", result.Data.Name);
            Assert.Equal("john@example.com", result.Data.Email);
            
            // Verify repository was called
            _mockUserRepository.Verify(r => r.GetByIdAsync(userId), Times.Once);
        }

        /// <summary>
        /// Test user not found scenario
        /// Demonstrates testing error cases
        /// </summary>
        [Fact]
        public async Task GetUserByIdAsync_WithNonExistentId_ReturnsNotFoundResponse()
        {
            // Arrange
            var userId = 999;
            
            _mockUserRepository
                .Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _userService.GetUserByIdAsync(userId);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Contains("not found", result.Message);
        }

        /// <summary>
        /// Test invalid ID validation
        /// Demonstrates input validation testing
        /// </summary>
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-999)]
        public async Task GetUserByIdAsync_WithInvalidId_ReturnsErrorResponse(int invalidId)
        {
            // Act
            var result = await _userService.GetUserByIdAsync(invalidId);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Contains("Invalid user ID", result.Message);
            
            // Verify repository was not called
            _mockUserRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Test exception handling
        /// Demonstrates testing error scenarios
        /// </summary>
        [Fact]
        public async Task GetUserByIdAsync_WhenRepositoryThrows_ReturnsErrorResponse()
        {
            // Arrange
            var userId = 1;
            
            _mockUserRepository
                .Setup(r => r.GetByIdAsync(userId))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _userService.GetUserByIdAsync(userId);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Contains("An error occurred", result.Message);
        }

        #endregion

        #region CreateUserAsync Tests

        /// <summary>
        /// Test successful user creation
        /// Demonstrates testing creation operations
        /// </summary>
        [Fact]
        public async Task CreateUserAsync_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var createDto = new CreateUserDto
            {
                Name = "Jane Smith",
                Email = "jane@example.com",
                Bio = "Software developer",
                Role = UserRole.User
            };

            var createdUser = CreateTestUser(1, createDto.Name, createDto.Email, createDto.Bio, createDto.Role ?? UserRole.User);

            _mockUserRepository
                .Setup(r => r.GetByEmailAsync(createDto.Email.ToLowerInvariant()))
                .ReturnsAsync((User?)null); // Email doesn't exist

            _mockUserRepository
                .Setup(r => r.CreateAsync(It.IsAny<User>()))
                .ReturnsAsync(createdUser);

            // Act
            var result = await _userService.CreateUserAsync(createDto);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(createDto.Name, result.Data.Name);
            Assert.Equal(createDto.Email.ToLowerInvariant(), result.Data.Email);
            
            // Verify repository calls
            _mockUserRepository.Verify(r => r.GetByEmailAsync(createDto.Email.ToLowerInvariant()), Times.Once);
            _mockUserRepository.Verify(r => r.CreateAsync(It.IsAny<User>()), Times.Once);
        }

        /// <summary>
        /// Test email already exists scenario
        /// Demonstrates business rule validation testing
        /// </summary>
        [Fact]
        public async Task CreateUserAsync_WithExistingEmail_ReturnsErrorResponse()
        {
            // Arrange
            var createDto = new CreateUserDto
            {
                Name = "Jane Smith",
                Email = "existing@example.com"
            };

            var existingUser = CreateTestUser(1, "Existing User", "existing@example.com");

            _mockUserRepository
                .Setup(r => r.GetByEmailAsync(createDto.Email.ToLowerInvariant()))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _userService.CreateUserAsync(createDto);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Contains("already exists", result.Message);
            
            // Verify create was not called
            _mockUserRepository.Verify(r => r.CreateAsync(It.IsAny<User>()), Times.Never);
        }

        /// <summary>
        /// Test validation error handling
        /// Demonstrates validation testing with invalid data
        /// </summary>
        [Theory]
        [InlineData("", "valid@example.com")] // Empty name
        [InlineData("Valid Name", "")] // Empty email
        [InlineData("A", "valid@example.com")] // Name too short
        public async Task CreateUserAsync_WithInvalidData_ReturnsValidationError(string name, string email)
        {
            // Arrange
            var createDto = new CreateUserDto
            {
                Name = name,
                Email = email
            };

            // Act
            var result = await _userService.CreateUserAsync(createDto);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.True(result.Errors.Any());
            
            // Verify repository was not called
            _mockUserRepository.Verify(r => r.GetByEmailAsync(It.IsAny<string>()), Times.Never);
            _mockUserRepository.Verify(r => r.CreateAsync(It.IsAny<User>()), Times.Never);
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Helper method to create test user instances
        /// Demonstrates test data creation patterns
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="name">User name</param>
        /// <param name="email">User email</param>
        /// <param name="bio">User biography</param>
        /// <param name="role">User role</param>
        /// <returns>Test user instance</returns>
        private static User CreateTestUser(
            int id, 
            string name, 
            string email, 
            string? bio = null, 
            UserRole role = UserRole.User)
        {
            var user = new User(name, email, bio, role);
            
            // Use reflection to set the ID (since it has a private setter)
            var idProperty = typeof(User).GetProperty("Id");
            idProperty?.SetValue(user, id);
            
            return user;
        }

        #endregion
    }
}