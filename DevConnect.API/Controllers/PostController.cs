using DevConnect.Infrastructure.Repositories;
using DevConnect.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DevConnect.API.Controllers
{
    /// <summary>
    /// Post controller handling HTTP requests for post operations
    /// This demonstrates a simpler controller pattern focused on posts
    /// Shows integration with repository pattern and response handling
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PostController : ControllerBase
    {
        private readonly IPostRepository _postRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<PostController> _logger;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        /// <param name="postRepository">Post repository dependency</param>
        /// <param name="userRepository">User repository dependency</param>
        /// <param name="logger">Logger dependency</param>
        public PostController(
            IPostRepository postRepository, 
            IUserRepository userRepository,
            ILogger<PostController> logger)
        {
            _postRepository = postRepository ?? throw new ArgumentNullException(nameof(postRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets a post by ID
        /// Demonstrates simple GET endpoint with repository pattern
        /// </summary>
        /// <param name="id">Post ID</param>
        /// <returns>Post data or error response</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<PostDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PostDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<PostDto>>> GetPost(int id)
        {
            _logger.LogInformation("Getting post with ID: {PostId}", id);

            try
            {
                if (id <= 0)
                {
                    var badRequestResponse = ResponseHelper.Error<PostDto>("Invalid post ID");
                    return BadRequest(badRequestResponse);
                }

                var post = await _postRepository.GetByIdAsync(id);
                if (post == null)
                {
                    var notFoundResponse = ResponseHelper.NotFound<PostDto>("Post", id);
                    return NotFound(notFoundResponse);
                }

                var postDto = MapToPostDto(post);
                var successResponse = ResponseHelper.Success(postDto, "Post retrieved successfully");
                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting post with ID: {PostId}", id);
                var errorResponse = ResponseHelper.Error<PostDto>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Gets posts with filtering and pagination
        /// Demonstrates complex query handling
        /// </summary>
        /// <param name="searchTerm">Search term for title or content</param>
        /// <param name="userId">Filter by user ID</param>
        /// <param name="isPublished">Filter by published status</param>
        /// <param name="page">Page number (default 1)</param>
        /// <param name="pageSize">Items per page (default 10)</param>
        /// <param name="sortBy">Sort field (default CreatedAt)</param>
        /// <param name="sortDirection">Sort direction (default desc)</param>
        /// <returns>Paginated posts list</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PaginatedPostsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PaginatedPostsDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<PaginatedPostsDto>>> GetPosts(
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? userId = null,
            [FromQuery] bool? isPublished = null,
            [FromQuery][Range(1, int.MaxValue)] int page = 1,
            [FromQuery][Range(1, 100)] int pageSize = 10,
            [FromQuery] string sortBy = "CreatedAt",
            [FromQuery] string sortDirection = "desc")
        {
            _logger.LogInformation("Getting posts with filters - SearchTerm: {SearchTerm}, UserId: {UserId}, IsPublished: {IsPublished}", 
                searchTerm, userId, isPublished);

            try
            {
                var (posts, totalCount) = await _postRepository.GetPostsAsync(
                    searchTerm, userId, isPublished, page, pageSize, sortBy, sortDirection);

                var postDtos = posts.Select(MapToPostDto).ToList();
                
                var paginatedResult = new PaginatedPostsDto
                {
                    Posts = postDtos,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize
                };

                var response = ResponseHelper.SuccessPaginated(
                    paginatedResult, totalCount, page, pageSize, "Posts retrieved successfully");
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting posts");
                var errorResponse = ResponseHelper.Error<PaginatedPostsDto>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Gets posts by a specific user
        /// Demonstrates user-specific filtering
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>User's posts</returns>
        [HttpGet("user/{userId:int}")]
        [ProducesResponseType(typeof(ApiResponse<List<PostDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<PostDto>>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<List<PostDto>>>> GetPostsByUser(int userId)
        {
            _logger.LogInformation("Getting posts for user with ID: {UserId}", userId);

            try
            {
                // Verify user exists
                var userExists = await _userRepository.ExistsAsync(userId);
                if (!userExists)
                {
                    var notFoundResponse = ResponseHelper.NotFound<List<PostDto>>("User", userId);
                    return NotFound(notFoundResponse);
                }

                var posts = await _postRepository.GetByUserIdAsync(userId);
                var postDtos = posts.Select(MapToPostDto).ToList();
                
                var successResponse = ResponseHelper.Success(postDtos, 
                    $"Retrieved {postDtos.Count} posts for user {userId}");
                
                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting posts for user: {UserId}", userId);
                var errorResponse = ResponseHelper.Error<List<PostDto>>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Gets popular posts based on likes
        /// Demonstrates specialized endpoints
        /// </summary>
        /// <param name="count">Number of popular posts to retrieve (default 10)</param>
        /// <returns>Popular posts list</returns>
        [HttpGet("popular")]
        [ProducesResponseType(typeof(ApiResponse<List<PostDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<PostDto>>>> GetPopularPosts(
            [FromQuery][Range(1, 50)] int count = 10)
        {
            _logger.LogInformation("Getting {Count} popular posts", count);

            try
            {
                var posts = await _postRepository.GetPopularPostsAsync(count);
                var postDtos = posts.Select(MapToPostDto).ToList();
                
                var successResponse = ResponseHelper.Success(postDtos, 
                    $"Retrieved {postDtos.Count} popular posts");
                
                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting popular posts");
                var errorResponse = ResponseHelper.Error<List<PostDto>>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Gets recent posts
        /// </summary>
        /// <param name="count">Number of recent posts to retrieve (default 10)</param>
        /// <returns>Recent posts list</returns>
        [HttpGet("recent")]
        [ProducesResponseType(typeof(ApiResponse<List<PostDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<PostDto>>>> GetRecentPosts(
            [FromQuery][Range(1, 50)] int count = 10)
        {
            _logger.LogInformation("Getting {Count} recent posts", count);

            try
            {
                var posts = await _postRepository.GetRecentPostsAsync(count);
                var postDtos = posts.Select(MapToPostDto).ToList();
                
                var successResponse = ResponseHelper.Success(postDtos, 
                    $"Retrieved {postDtos.Count} recent posts");
                
                return Ok(successResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting recent posts");
                var errorResponse = ResponseHelper.Error<List<PostDto>>("An unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        /// <summary>
        /// Maps Post entity to PostDto
        /// Demonstrates mapping between domain and DTO layers
        /// </summary>
        /// <param name="post">Post entity</param>
        /// <returns>Post DTO</returns>
        private static PostDto MapToPostDto(DevConnect.Domain.Entities.Post post)
        {
            return new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                Summary = post.GetSummary(),
                Tags = post.GetTagsList(),
                UserId = post.UserId,
                UserName = post.User?.Name ?? "Unknown",
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt,
                IsPublished = post.IsPublished,
                LikesCount = post.LikesCount
            };
        }
    }

    /// <summary>
    /// DTO for Post data transfer
    /// Demonstrates DTOs for API responses
    /// </summary>
    public class PostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsPublished { get; set; }
        public int LikesCount { get; set; }
    }

    /// <summary>
    /// DTO for paginated posts response
    /// </summary>
    public class PaginatedPostsDto
    {
        public List<PostDto> Posts { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }
}