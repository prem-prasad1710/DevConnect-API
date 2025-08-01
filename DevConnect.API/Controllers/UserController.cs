using DevConnect.Application.DTOs;
using DevConnect.Application.Services;
using DevConnect.Domain.Enums;
using DevConnect.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DevConnect.API.Controllers
{
    /// <summary>
    /// User controller handling HTTP requests for user operations
    /// This demonstrates:
    /// - RESTful API design
    /// - HTTP status codes and responses
    /// - Input validation with data annotations
    /// - Dependency injection in controllers
    /// - Error handling and exception management
    /// - Route configuration and parameter binding
    /// - Action result patterns
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        /// <summary>
        /// Constructor with dependency injection
        /// Demonstrates DI pattern in ASP.NET Core controllers
        /// </summary>
        /// <param name="userService">User service dependency</param>
        /// <param name="logger">Logger dependency for structured logging</param>
        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets a user by ID
        /// Demonstrates GET endpoint with route parameters
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User data or error response</returns>
        /// <response code="200">User found and returned successfully</response>
        /// <response code="404">User not found</response>
        /// <response code="400">Invalid user ID provided</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(int id)
        {
            _logger.LogInformation("Getting user with ID: {UserId}", id);

            try
            {
                var result = await _userService.GetUserByIdAsync(id);
                
                if (result.Success)
                {
                    _logger.LogInformation("Successfully retrieved user with ID: {UserId}", id);
                    return Ok(result);
                }
                
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user with ID: {UserId}", id);
                var errorResponse = ResponseHelper.Error<UserDto>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Gets a user by email address
        /// Demonstrates query parameter binding and validation
        /// </summary>
        /// <param name="email">User email address</param>
        /// <returns>User data or error response</returns>
        [HttpGet("by-email")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUserByEmail(
            [Required][EmailAddress] string email)
        {
            _logger.LogInformation("Getting user with email: {Email}", email);

            try
            {
                var result = await _userService.GetUserByEmailAsync(email);
                
                if (result.Success)
                {
                    _logger.LogInformation("Successfully retrieved user with email: {Email}", email);
                    return Ok(result);
                }
                
                _logger.LogWarning("User with email {Email} not found", email);
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user with email: {Email}", email);
                var errorResponse = ResponseHelper.Error<UserDto>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Gets users with search and pagination
        /// Demonstrates complex query parameters and model binding
        /// </summary>
        /// <param name="searchDto">Search and pagination parameters</param>
        /// <returns>Paginated users list</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PaginatedUsersDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PaginatedUsersDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<PaginatedUsersDto>>> GetUsers([FromQuery] UserSearchDto searchDto)
        {
            _logger.LogInformation("Getting users with search parameters: {@SearchDto}", searchDto);

            try
            {
                var result = await _userService.GetUsersAsync(searchDto);
                
                if (result.Success)
                {
                    _logger.LogInformation("Successfully retrieved {Count} users", result.Data?.Users.Count ?? 0);
                    return Ok(result);
                }
                
                _logger.LogWarning("Failed to retrieve users: {Errors}", string.Join(", ", result.Errors));
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting users");
                var errorResponse = ResponseHelper.Error<PaginatedUsersDto>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Creates a new user
        /// Demonstrates POST endpoint with request body validation
        /// </summary>
        /// <param name="createUserDto">User creation data</param>
        /// <returns>Created user data</returns>
        /// <response code="201">User created successfully</response>
        /// <response code="400">Invalid input data or validation errors</response>
        /// <response code="409">User with email already exists</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser([FromBody] CreateUserDto createUserDto)
        {
            _logger.LogInformation("Creating new user with email: {Email}", createUserDto?.Email);

            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for user creation: {@ModelState}", ModelState);
                    var validationErrors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    var validationResponse = ResponseHelper.ValidationError<UserDto>(validationErrors);
                    return BadRequest(validationResponse);
                }

                var result = await _userService.CreateUserAsync(createUserDto);
                
                if (result.Success)
                {
                    _logger.LogInformation("Successfully created user with ID: {UserId}", result.Data?.Id);
                    return CreatedAtAction(
                        nameof(GetUser), 
                        new { id = result.Data!.Id }, 
                        result);
                }
                
                _logger.LogWarning("Failed to create user: {Errors}", string.Join(", ", result.Errors));
                
                // Check if it's a conflict (email already exists)
                if (result.Message.Contains("already exists"))
                {
                    return Conflict(result);
                }
                
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating user");
                var errorResponse = ResponseHelper.Error<UserDto>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Updates an existing user
        /// Demonstrates PUT endpoint for updates
        /// </summary>
        /// <param name="id">User ID to update</param>
        /// <param name="updateUserDto">Update data</param>
        /// <returns>Updated user data</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
        {
            _logger.LogInformation("Updating user with ID: {UserId}", id);

            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for user update: {@ModelState}", ModelState);
                    var validationErrors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    var validationResponse = ResponseHelper.ValidationError<UserDto>(validationErrors);
                    return BadRequest(validationResponse);
                }

                var result = await _userService.UpdateUserAsync(id, updateUserDto);
                
                if (result.Success)
                {
                    _logger.LogInformation("Successfully updated user with ID: {UserId}", id);
                    return Ok(result);
                }
                
                _logger.LogWarning("Failed to update user with ID {UserId}: {Errors}", id, string.Join(", ", result.Errors));
                
                if (result.Message.Contains("not found"))
                {
                    return NotFound(result);
                }
                
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating user with ID: {UserId}", id);
                var errorResponse = ResponseHelper.Error<UserDto>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Deletes a user
        /// Demonstrates DELETE endpoint
        /// </summary>
        /// <param name="id">User ID to delete</param>
        /// <returns>Success or error response</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<object>>> DeleteUser(int id)
        {
            _logger.LogInformation("Deleting user with ID: {UserId}", id);

            try
            {
                var result = await _userService.DeleteUserAsync(id);
                
                if (result.Success)
                {
                    _logger.LogInformation("Successfully deleted user with ID: {UserId}", id);
                    return Ok(result);
                }
                
                _logger.LogWarning("Failed to delete user with ID {UserId}: {Message}", id, result.Message);
                
                if (result.Message.Contains("not found"))
                {
                    return NotFound(result);
                }
                
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting user with ID: {UserId}", id);
                var errorResponse = ResponseHelper.Error<object>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Changes a user's role
        /// Demonstrates PATCH endpoint for partial updates
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="roleDto">New role data</param>
        /// <returns>Updated user data</returns>
        [HttpPatch("{id:int}/role")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ApiResponse<UserDto>>> ChangeUserRole(int id, [FromBody] ChangeUserRoleDto roleDto)
        {
            _logger.LogInformation("Changing role for user with ID: {UserId} to {NewRole}", id, roleDto?.NewRole);

            try
            {
                if (!ModelState.IsValid)
                {
                    var validationErrors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    var validationResponse = ResponseHelper.ValidationError<UserDto>(validationErrors);
                    return BadRequest(validationResponse);
                }

                // In a real application, you would get the current user's role from authentication
                // For this demo, we'll assume the requesting user is an Admin
                var currentUserRole = UserRole.Admin;

                var result = await _userService.ChangeUserRoleAsync(id, roleDto, currentUserRole);
                
                if (result.Success)
                {
                    _logger.LogInformation("Successfully changed role for user with ID: {UserId}", id);
                    return Ok(result);
                }
                
                _logger.LogWarning("Failed to change role for user with ID {UserId}: {Errors}", id, string.Join(", ", result.Errors));
                
                if (result.Message.Contains("not found"))
                {
                    return NotFound(result);
                }
                
                if (result.Message.Contains("admin") || result.Message.Contains("permission"))
                {
                    return Forbid();
                }
                
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while changing role for user with ID: {UserId}", id);
                var errorResponse = ResponseHelper.Error<UserDto>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Deactivates a user account
        /// Demonstrates soft delete operations
        /// </summary>
        /// <param name="id">User ID to deactivate</param>
        /// <returns>Success or error response</returns>
        [HttpPost("{id:int}/deactivate")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<object>>> DeactivateUser(int id)
        {
            _logger.LogInformation("Deactivating user with ID: {UserId}", id);

            try
            {
                var result = await _userService.DeactivateUserAsync(id);
                
                if (result.Success)
                {
                    _logger.LogInformation("Successfully deactivated user with ID: {UserId}", id);
                    return Ok(result);
                }
                
                _logger.LogWarning("Failed to deactivate user with ID {UserId}: {Message}", id, result.Message);
                
                if (result.Message.Contains("not found"))
                {
                    return NotFound(result);
                }
                
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deactivating user with ID: {UserId}", id);
                var errorResponse = ResponseHelper.Error<object>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Reactivates a user account
        /// Demonstrates account reactivation
        /// </summary>
        /// <param name="id">User ID to reactivate</param>
        /// <returns>Success or error response</returns>
        [HttpPost("{id:int}/reactivate")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<object>>> ReactivateUser(int id)
        {
            _logger.LogInformation("Reactivating user with ID: {UserId}", id);

            try
            {
                var result = await _userService.ReactivateUserAsync(id);
                
                if (result.Success)
                {
                    _logger.LogInformation("Successfully reactivated user with ID: {UserId}", id);
                    return Ok(result);
                }
                
                _logger.LogWarning("Failed to reactivate user with ID {UserId}: {Message}", id, result.Message);
                
                if (result.Message.Contains("not found"))
                {
                    return NotFound(result);
                }
                
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while reactivating user with ID: {UserId}", id);
                var errorResponse = ResponseHelper.Error<object>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }
    }
}