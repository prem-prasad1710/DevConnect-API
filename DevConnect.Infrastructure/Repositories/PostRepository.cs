using DevConnect.Domain.Entities;
using DevConnect.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace DevConnect.Infrastructure.Repositories
{
    /// <summary>
    /// Interface defining post repository operations
    /// This demonstrates repository pattern for Post entity
    /// </summary>
    public interface IPostRepository
    {
        Task<Post?> GetByIdAsync(int id);
        Task<List<Post>> GetByUserIdAsync(int userId);
        Task<(List<Post> Posts, int TotalCount)> GetPostsAsync(
            string? searchTerm = null,
            int? userId = null,
            bool? isPublished = null,
            int page = 1,
            int pageSize = 10,
            string sortBy = "CreatedAt",
            string sortDirection = "desc");
        Task<Post> CreateAsync(Post post);
        Task<Post> UpdateAsync(Post post);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<List<Post>> GetPopularPostsAsync(int count = 10);
        Task<List<Post>> GetRecentPostsAsync(int count = 10);
        Task<int> GetPostCountByUserAsync(int userId);
    }

    /// <summary>
    /// Implementation of post repository using Entity Framework
    /// Demonstrates repository pattern for complex entity relationships
    /// </summary>
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        /// <param name="context">Database context</param>
        public PostRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets a post by ID including user information
        /// Demonstrates navigation property loading
        /// </summary>
        /// <param name="id">Post ID</param>
        /// <returns>Post entity or null if not found</returns>
        public async Task<Post?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Posts
                    .Include(p => p.User) // Load related user
                    .FirstOrDefaultAsync(p => p.Id == id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error retrieving post with ID {id}", ex);
            }
        }

        /// <summary>
        /// Gets all posts by a specific user
        /// Demonstrates filtered queries
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>List of user's posts</returns>
        public async Task<List<Post>> GetByUserIdAsync(int userId)
        {
            try
            {
                return await _context.Posts
                    .Include(p => p.User)
                    .Where(p => p.UserId == userId)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error retrieving posts for user {userId}", ex);
            }
        }

        /// <summary>
        /// Gets posts with search, filtering, sorting, and pagination
        /// Demonstrates complex querying for posts
        /// </summary>
        /// <param name="searchTerm">Search term for title or content</param>
        /// <param name="userId">Filter by user ID</param>
        /// <param name="isPublished">Filter by published status</param>
        /// <param name="page">Page number</param>
        /// <param name="pageSize">Items per page</param>
        /// <param name="sortBy">Field to sort by</param>
        /// <param name="sortDirection">Sort direction</param>
        /// <returns>Tuple of posts and total count</returns>
        public async Task<(List<Post> Posts, int TotalCount)> GetPostsAsync(
            string? searchTerm = null,
            int? userId = null,
            bool? isPublished = null,
            int page = 1,
            int pageSize = 10,
            string sortBy = "CreatedAt",
            string sortDirection = "desc")
        {
            try
            {
                var query = _context.Posts.Include(p => p.User).AsQueryable();

                // Apply search filter
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var search = searchTerm.ToLower();
                    query = query.Where(p => 
                        p.Title.ToLower().Contains(search) || 
                        p.Content.ToLower().Contains(search) ||
                        (p.Tags != null && p.Tags.ToLower().Contains(search)));
                }

                // Apply user filter
                if (userId.HasValue)
                {
                    query = query.Where(p => p.UserId == userId.Value);
                }

                // Apply published status filter
                if (isPublished.HasValue)
                {
                    query = query.Where(p => p.IsPublished == isPublished.Value);
                }

                // Get total count
                var totalCount = await query.CountAsync();

                // Apply sorting
                query = ApplySorting(query, sortBy, sortDirection);

                // Apply pagination
                var posts = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (posts, totalCount);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error retrieving posts with filters", ex);
            }
        }

        /// <summary>
        /// Creates a new post
        /// </summary>
        /// <param name="post">Post entity to create</param>
        /// <returns>Created post with assigned ID</returns>
        public async Task<Post> CreateAsync(Post post)
        {
            try
            {
                if (post == null)
                    throw new ArgumentNullException(nameof(post));

                _context.Posts.Add(post);
                await _context.SaveChangesAsync();
                
                // Reload with user information
                return await GetByIdAsync(post.Id) ?? post;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error creating post", ex);
            }
        }

        /// <summary>
        /// Updates an existing post
        /// </summary>
        /// <param name="post">Post entity to update</param>
        /// <returns>Updated post entity</returns>
        public async Task<Post> UpdateAsync(Post post)
        {
            try
            {
                if (post == null)
                    throw new ArgumentNullException(nameof(post));

                _context.Posts.Update(post);
                await _context.SaveChangesAsync();
                
                // Reload with user information
                return await GetByIdAsync(post.Id) ?? post;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error updating post with ID {post.Id}", ex);
            }
        }

        /// <summary>
        /// Deletes a post by ID
        /// </summary>
        /// <param name="id">Post ID to delete</param>
        /// <returns>True if deleted successfully</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var post = await _context.Posts.FindAsync(id);
                if (post == null)
                    return false;

                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error deleting post with ID {id}", ex);
            }
        }

        /// <summary>
        /// Checks if a post exists
        /// </summary>
        /// <param name="id">Post ID to check</param>
        /// <returns>True if post exists</returns>
        public async Task<bool> ExistsAsync(int id)
        {
            try
            {
                return await _context.Posts.AnyAsync(p => p.Id == id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error checking if post exists with ID {id}", ex);
            }
        }

        /// <summary>
        /// Gets popular posts based on likes count
        /// Demonstrates ordering by computed values
        /// </summary>
        /// <param name="count">Number of popular posts to retrieve</param>
        /// <returns>List of popular posts</returns>
        public async Task<List<Post>> GetPopularPostsAsync(int count = 10)
        {
            try
            {
                return await _context.Posts
                    .Include(p => p.User)
                    .Where(p => p.IsPublished)
                    .OrderByDescending(p => p.LikesCount)
                    .ThenByDescending(p => p.CreatedAt)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error retrieving popular posts", ex);
            }
        }

        /// <summary>
        /// Gets recently created posts
        /// </summary>
        /// <param name="count">Number of recent posts to retrieve</param>
        /// <returns>List of recent posts</returns>
        public async Task<List<Post>> GetRecentPostsAsync(int count = 10)
        {
            try
            {
                return await _context.Posts
                    .Include(p => p.User)
                    .Where(p => p.IsPublished)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error retrieving recent posts", ex);
            }
        }

        /// <summary>
        /// Gets the count of posts by a specific user
        /// Demonstrates counting with filters
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>Number of posts by the user</returns>
        public async Task<int> GetPostCountByUserAsync(int userId)
        {
            try
            {
                return await _context.Posts
                    .CountAsync(p => p.UserId == userId);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error getting post count for user {userId}", ex);
            }
        }

        /// <summary>
        /// Applies dynamic sorting to post query
        /// </summary>
        /// <param name="query">Post query to sort</param>
        /// <param name="sortBy">Field to sort by</param>
        /// <param name="sortDirection">Sort direction</param>
        /// <returns>Sorted query</returns>
        private static IQueryable<Post> ApplySorting(IQueryable<Post> query, string sortBy, string sortDirection)
        {
            var isDescending = sortDirection.ToLower() == "desc";

            return sortBy.ToLower() switch
            {
                "id" => isDescending ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id),
                "title" => isDescending ? query.OrderByDescending(p => p.Title) : query.OrderBy(p => p.Title),
                "createdat" => isDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
                "updatedat" => isDescending ? query.OrderByDescending(p => p.UpdatedAt) : query.OrderBy(p => p.UpdatedAt),
                "likescount" => isDescending ? query.OrderByDescending(p => p.LikesCount) : query.OrderBy(p => p.LikesCount),
                "userid" => isDescending ? query.OrderByDescending(p => p.UserId) : query.OrderBy(p => p.UserId),
                _ => isDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt)
            };
        }
    }
}