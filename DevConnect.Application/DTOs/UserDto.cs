using DevConnect.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DevConnect.Application.DTOs
{
    /// <summary>
    /// Data Transfer Object for User entity
    /// This demonstrates:
    /// - DTO pattern for data transfer between layers
    /// - Separation of concerns (API models vs Domain models)
    /// - Validation attributes for API input
    /// - Different DTOs for different operations
    /// </summary>
    
    /// <summary>
    /// DTO for returning user information (Read operations)
    /// Used when sending user data to clients
    /// </summary>
    public class UserDto
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        public string? Bio { get; set; }
        
        public UserRole Role { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime? UpdatedAt { get; set; }
        
        public bool IsActive { get; set; }
        
        /// <summary>
        /// Number of posts by this user
        /// Demonstrates computed properties in DTOs
        /// </summary>
        public int PostsCount { get; set; }
    }

    /// <summary>
    /// DTO for creating new users (Create operations)
    /// Contains only the fields needed for user creation
    /// </summary>
    public class CreateUserDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
        public string Email { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Bio cannot exceed 500 characters")]
        public string? Bio { get; set; }

        /// <summary>
        /// Optional role assignment (defaults to User if not specified)
        /// </summary>
        public UserRole? Role { get; set; }
    }

    /// <summary>
    /// DTO for updating existing users (Update operations)
    /// Similar to CreateUserDto but may have different validation rules
    /// </summary>
    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
        public string Email { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Bio cannot exceed 500 characters")]
        public string? Bio { get; set; }
    }

    /// <summary>
    /// DTO for user login/authentication
    /// Contains minimal information needed for authentication
    /// </summary>
    public class LoginUserDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for simple user references
    /// Used when you need basic user info in other DTOs (like in PostDto)
    /// </summary>
    public class UserSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }

    /// <summary>
    /// DTO for role management operations
    /// Used by administrators to change user roles
    /// </summary>
    public class ChangeUserRoleDto
    {
        [Required(ErrorMessage = "New role is required")]
        public UserRole NewRole { get; set; }
    }

    /// <summary>
    /// DTO for user search and filtering
    /// Demonstrates query parameter DTOs
    /// </summary>
    public class UserSearchDto
    {
        /// <summary>
        /// Search term for name or email
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Filter by role
        /// </summary>
        public UserRole? Role { get; set; }

        /// <summary>
        /// Filter by active status
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Page number for pagination (1-based)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0")]
        public int Page { get; set; } = 1;

        /// <summary>
        /// Number of items per page
        /// </summary>
        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// Sort field
        /// </summary>
        public string? SortBy { get; set; } = "CreatedAt";

        /// <summary>
        /// Sort direction (asc/desc)
        /// </summary>
        public string SortDirection { get; set; } = "desc";
    }

    /// <summary>
    /// DTO for paginated user results
    /// Demonstrates pagination response pattern
    /// </summary>
    public class PaginatedUsersDto
    {
        public List<UserDto> Users { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }
}