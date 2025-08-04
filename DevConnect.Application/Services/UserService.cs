using DevConnect.Application.DTOs;
using DevConnect.Application.Validators;
using DevConnect.Domain.Entities;
using DevConnect.Domain.Enums;
using DevConnect.Infrastructure.Repositories;
using DevConnect.Shared.Helpers;

namespace DevConnect.Application.Services
{
    /// <summary>
    /// User service containing business logic for user operations
    /// This demonstrates:
    /// - Service layer pattern
    /// - Dependency injection
    /// - Business logic separation from controllers
    /// - DTO to Entity mapping
    /// - Error handling and validation
    /// - Async/await patterns
    /// </summary>
    public interface IUserService
    {
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int id);
        Task<ApiResponse<UserDto>> GetUserByEmailAsync(string email);
        Task<ApiResponse<PaginatedUsersDto>> GetUsersAsync(UserSearchDto searchDto);
        Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto createUserDto);
        Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<ApiResponse<object>> DeleteUserAsync(int id);
        Task<ApiResponse<UserDto>> ChangeUserRoleAsync(int id, ChangeUserRoleDto roleDto, UserRole currentUserRole);
        Task<ApiResponse<object>> DeactivateUserAsync(int id);
        Task<ApiResponse<object>> ReactivateUserAsync(int id);
    }

    /// <summary>
    /// Implementation of the user service
    /// Demonstrates dependency injection and service implementation patterns
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// Constructor with dependency injection
        /// Demonstrates DI pattern in services
        /// </summary>
        /// <param name="userRepository">User repository dependency</param>
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        /// <summary>
        /// Gets a user by ID
        /// Demonstrates simple retrieval with error handling
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User DTO or error response</returns>
        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ResponseHelper.Error<UserDto>("Invalid user ID");
                }

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return ResponseHelper.NotFound<UserDto>("User", id);
                }

                var userDto = MapToUserDto(user);
                return ResponseHelper.Success(userDto, "User retrieved successfully");
            }
            catch (Exception ex)
            {
                return ResponseHelper.Error<UserDto>($"An error occurred while retrieving the user: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a user by email address
        /// Demonstrates alternative lookup methods
        /// </summary>
        /// <param name="email">User email</param>
        /// <returns>User DTO or error response</returns>
        public async Task<ApiResponse<UserDto>> GetUserByEmailAsync(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return ResponseHelper.Error<UserDto>("Email is required");
                }

                var user = await _userRepository.GetByEmailAsync(email.Trim().ToLowerInvariant());
                if (user == null)
                {
                    return ResponseHelper.NotFound<UserDto>("User with this email");
                }

                var userDto = MapToUserDto(user);
                return ResponseHelper.Success(userDto, "User retrieved successfully");
            }
            catch (Exception ex)
            {
                return ResponseHelper.Error<UserDto>($"An error occurred while retrieving the user: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets users with search and pagination
        /// Demonstrates complex querying and pagination
        /// </summary>
        /// <param name="searchDto">Search and pagination parameters</param>
        /// <returns>Paginated users or error response</returns>
        public async Task<ApiResponse<PaginatedUsersDto>> GetUsersAsync(UserSearchDto searchDto)
        {
            try
            {
                // Validate search parameters
                var validationResult = UserValidator.ValidateUserSearch(searchDto);
                if (!validationResult.IsValid)
                {
                    return ResponseHelper.ValidationError<PaginatedUsersDto>(validationResult.Errors);
                }

                var (users, totalCount) = await _userRepository.GetUsersAsync(
                    searchDto.SearchTerm,
                    searchDto.Role,
                    searchDto.IsActive,
                    searchDto.Page,
                    searchDto.PageSize,
                    searchDto.SortBy ?? "CreatedAt",
                    searchDto.SortDirection ?? "desc"
                );

                var userDtos = users.Select(MapToUserDto).ToList();
                var paginatedResult = new PaginatedUsersDto
                {
                    Users = userDtos,
                    TotalCount = totalCount,
                    Page = searchDto.Page,
                    PageSize = searchDto.PageSize
                };

                return ResponseHelper.SuccessPaginated(
                    paginatedResult,
                    totalCount,
                    searchDto.Page,
                    searchDto.PageSize,
                    "Users retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                return ResponseHelper.Error<PaginatedUsersDto>($"An error occurred while retrieving users: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a new user
        /// Demonstrates creation workflow with validation
        /// </summary>
        /// <param name="createUserDto">User creation data</param>
        /// <returns>Created user DTO or error response</returns>
        public async Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto createUserDto)
        {
            try
            {
                // Validate input
                var validationResult = UserValidator.ValidateCreateUser(createUserDto);
                if (!validationResult.IsValid)
                {
                    return ResponseHelper.ValidationError<UserDto>(validationResult.Errors);
                }

                // Check if email already exists
                var existingUser = await _userRepository.GetByEmailAsync(createUserDto.Email.Trim().ToLowerInvariant());
                if (existingUser != null)
                {
                    return ResponseHelper.Error<UserDto>("A user with this email already exists");
                }

                // Create domain entity
                var user = new User(
                    createUserDto.Name.Trim(),
                    createUserDto.Email.Trim().ToLowerInvariant(),
                    createUserDto.Bio?.Trim(),
                    createUserDto.Role ?? UserRole.User
                );

                // Save to repository
                var createdUser = await _userRepository.CreateAsync(user);
                var userDto = MapToUserDto(createdUser);

                return ResponseHelper.Success(userDto, "User created successfully");
            }
            catch (Exception ex)
            {
                return ResponseHelper.Error<UserDto>($"An error occurred while creating the user: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing user
        /// Demonstrates update workflow with validation
        /// </summary>
        /// <param name="id">User ID to update</param>
        /// <param name="updateUserDto">Update data</param>
        /// <returns>Updated user DTO or error response</returns>
        public async Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            try
            {
                if (id <= 0)
                {
                    return ResponseHelper.Error<UserDto>("Invalid user ID");
                }

                // Validate input
                var validationResult = UserValidator.ValidateUpdateUser(updateUserDto);
                if (!validationResult.IsValid)
                {
                    return ResponseHelper.ValidationError<UserDto>(validationResult.Errors);
                }

                // Get existing user
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return ResponseHelper.NotFound<UserDto>("User", id);
                }

                // Update user properties
                user.UpdateProfile(updateUserDto.Name.Trim(), updateUserDto.Email.Trim(), updateUserDto.Bio?.Trim());

                // Save changes
                var updatedUser = await _userRepository.UpdateAsync(user);
                var userDto = MapToUserDto(updatedUser);

                return ResponseHelper.Success(userDto, "User updated successfully");
            }
            catch (Exception ex)
            {
                return ResponseHelper.Error<UserDto>($"An error occurred while updating the user: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a user (hard delete)
        /// Demonstrates deletion operations
        /// </summary>
        /// <param name="id">User ID to delete</param>
        /// <returns>Success or error response</returns>
        public async Task<ApiResponse<object>> DeleteUserAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ResponseHelper.Error<object>("Invalid user ID");
                }

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return ResponseHelper.NotFound<object>("User", id);
                }

                await _userRepository.DeleteAsync(id);
                return ResponseHelper.Success("User deleted successfully");
            }
            catch (Exception ex)
            {
                return ResponseHelper.Error<object>($"An error occurred while deleting the user: {ex.Message}");
            }
        }

        /// <summary>
        /// Changes a user's role
        /// Demonstrates role management with authorization
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="roleDto">New role data</param>
        /// <param name="currentUserRole">Role of the user making the change</param>
        /// <returns>Updated user DTO or error response</returns>
        public async Task<ApiResponse<UserDto>> ChangeUserRoleAsync(int id, ChangeUserRoleDto roleDto, UserRole currentUserRole)
        {
            try
            {
                if (id <= 0)
                {
                    return ResponseHelper.Error<UserDto>("Invalid user ID");
                }

                // Validate role change
                var validationResult = UserValidator.ValidateRoleChange(roleDto, currentUserRole);
                if (!validationResult.IsValid)
                {
                    return ResponseHelper.ValidationError<UserDto>(validationResult.Errors);
                }

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return ResponseHelper.NotFound<UserDto>("User", id);
                }

                // Change role
                user.ChangeRole(roleDto.NewRole);

                // Save changes
                var updatedUser = await _userRepository.UpdateAsync(user);
                var userDto = MapToUserDto(updatedUser);

                return ResponseHelper.Success(userDto, "User role updated successfully");
            }
            catch (Exception ex)
            {
                return ResponseHelper.Error<UserDto>($"An error occurred while changing user role: {ex.Message}");
            }
        }

        /// <summary>
        /// Deactivates a user account (soft delete)
        /// Demonstrates soft delete pattern
        /// </summary>
        /// <param name="id">User ID to deactivate</param>
        /// <returns>Success or error response</returns>
        public async Task<ApiResponse<object>> DeactivateUserAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ResponseHelper.Error<object>("Invalid user ID");
                }

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return ResponseHelper.NotFound<object>("User", id);
                }

                if (!user.IsActive)
                {
                    return ResponseHelper.Error<object>("User is already deactivated");
                }

                user.Deactivate();
                await _userRepository.UpdateAsync(user);

                return ResponseHelper.Success("User deactivated successfully");
            }
            catch (Exception ex)
            {
                return ResponseHelper.Error<object>($"An error occurred while deactivating the user: {ex.Message}");
            }
        }

        /// <summary>
        /// Reactivates a user account
        /// Demonstrates account reactivation
        /// </summary>
        /// <param name="id">User ID to reactivate</param>
        /// <returns>Success or error response</returns>
        public async Task<ApiResponse<object>> ReactivateUserAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ResponseHelper.Error<object>("Invalid user ID");
                }

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return ResponseHelper.NotFound<object>("User", id);
                }

                if (user.IsActive)
                {
                    return ResponseHelper.Error<object>("User is already active");
                }

                user.Reactivate();
                await _userRepository.UpdateAsync(user);

                return ResponseHelper.Success("User reactivated successfully");
            }
            catch (Exception ex)
            {
                return ResponseHelper.Error<object>($"An error occurred while reactivating the user: {ex.Message}");
            }
        }

        /// <summary>
        /// Maps a User entity to UserDto
        /// Demonstrates mapping pattern between domain and DTOs
        /// </summary>
        /// <param name="user">User entity</param>
        /// <returns>User DTO</returns>
        private static UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Bio = user.Bio,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsActive = user.IsActive,
                PostsCount = user.Posts?.Count ?? 0
            };
        }
    }
}