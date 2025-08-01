using DevConnect.Domain.Entities;
using DevConnect.Domain.Enums;
using DevConnect.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace DevConnect.Infrastructure.Repositories
{
    /// <summary>
    /// Interface defining user repository operations
    /// This demonstrates:
    /// - Repository pattern
    /// - Interface segregation
    /// - Async operations
    /// - CRUD operations
    /// </summary>
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<(List<User> Users, int TotalCount)> GetUsersAsync(
            string? searchTerm = null,
            UserRole? role = null,
            bool? isActive = null,
            int page = 1,
            int pageSize = 10,
            string sortBy = "CreatedAt",
            string sortDirection = "desc");
        Task<User> CreateAsync(User user);
        Task<User> UpdateAsync(User user);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);
        Task<int> GetUserCountAsync();
        Task<List<User>> GetRecentUsersAsync(int count = 10);
    }

    /// <summary>
    /// Implementation of user repository using Entity Framework
    /// Demonstrates repository pattern with EF Core
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Constructor with dependency injection of DB context
        /// </summary>
        /// <param name="context">Database context</param>
        public UserRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets a user by ID including related posts
        /// Demonstrates basic entity retrieval with navigation properties
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User entity or null if not found</returns>
        public async Task<User?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Posts) // Load related posts
                    .FirstOrDefaultAsync(u => u.Id == id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error retrieving user with ID {id}", ex);
            }
        }

        /// <summary>
        /// Gets a user by email address
        /// Demonstrates unique field lookup
        /// </summary>
        /// <param name="email">Email address (case-insensitive)</param>
        /// <returns>User entity or null if not found</returns>
        public async Task<User?> GetByEmailAsync(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return null;

                return await _context.Users
                    .Include(u => u.Posts)
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error retrieving user with email {email}", ex);
            }
        }

        /// <summary>
        /// Gets users with search, filtering, sorting, and pagination
        /// Demonstrates complex querying patterns
        /// </summary>
        /// <param name="searchTerm">Search term for name or email</param>
        /// <param name="role">Filter by role</param>
        /// <param name="isActive">Filter by active status</param>
        /// <param name="page">Page number (1-based)</param>
        /// <param name="pageSize">Items per page</param>
        /// <param name="sortBy">Field to sort by</param>
        /// <param name="sortDirection">Sort direction (asc/desc)</param>
        /// <returns>Tuple of users list and total count</returns>
        public async Task<(List<User> Users, int TotalCount)> GetUsersAsync(
            string? searchTerm = null,
            UserRole? role = null,
            bool? isActive = null,
            int page = 1,
            int pageSize = 10,
            string sortBy = "CreatedAt",
            string sortDirection = "desc")
        {
            try
            {
                var query = _context.Users.Include(u => u.Posts).AsQueryable();

                // Apply search filter
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var search = searchTerm.ToLower();
                    query = query.Where(u => 
                        u.Name.ToLower().Contains(search) || 
                        u.Email.ToLower().Contains(search));
                }

                // Apply role filter
                if (role.HasValue)
                {
                    query = query.Where(u => u.Role == role.Value);
                }

                // Apply active status filter
                if (isActive.HasValue)
                {
                    query = query.Where(u => u.IsActive == isActive.Value);
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync();

                // Apply sorting
                query = ApplySorting(query, sortBy, sortDirection);

                // Apply pagination
                var users = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (users, totalCount);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error retrieving users with filters", ex);
            }
        }

        /// <summary>
        /// Creates a new user
        /// Demonstrates entity creation with EF Core
        /// </summary>
        /// <param name="user">User entity to create</param>
        /// <returns>Created user with assigned ID</returns>
        public async Task<User> CreateAsync(User user)
        {
            try
            {
                if (user == null)
                    throw new ArgumentNullException(nameof(user));

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return user;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error creating user", ex);
            }
        }

        /// <summary>
        /// Updates an existing user
        /// Demonstrates entity updates with EF Core
        /// </summary>
        /// <param name="user">User entity to update</param>
        /// <returns>Updated user entity</returns>
        public async Task<User> UpdateAsync(User user)
        {
            try
            {
                if (user == null)
                    throw new ArgumentNullException(nameof(user));

                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return user;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error updating user with ID {user.Id}", ex);
            }
        }

        /// <summary>
        /// Deletes a user by ID
        /// Demonstrates entity deletion (hard delete)
        /// </summary>
        /// <param name="id">User ID to delete</param>
        /// <returns>True if deleted successfully, false if not found</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                    return false;

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error deleting user with ID {id}", ex);
            }
        }

        /// <summary>
        /// Checks if a user exists by ID
        /// Demonstrates existence checking
        /// </summary>
        /// <param name="id">User ID to check</param>
        /// <returns>True if user exists, false otherwise</returns>
        public async Task<bool> ExistsAsync(int id)
        {
            try
            {
                return await _context.Users.AnyAsync(u => u.Id == id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error checking if user exists with ID {id}", ex);
            }
        }

        /// <summary>
        /// Checks if an email address is already in use
        /// Demonstrates unique constraint checking
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <param name="excludeUserId">User ID to exclude from check (for updates)</param>
        /// <returns>True if email exists, false otherwise</returns>
        public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return false;

                var query = _context.Users.Where(u => u.Email.ToLower() == email.ToLower());
                
                if (excludeUserId.HasValue)
                {
                    query = query.Where(u => u.Id != excludeUserId.Value);
                }

                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error checking if email exists: {email}", ex);
            }
        }

        /// <summary>
        /// Gets the total count of users
        /// Demonstrates aggregate operations
        /// </summary>
        /// <returns>Total number of users</returns>
        public async Task<int> GetUserCountAsync()
        {
            try
            {
                return await _context.Users.CountAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error getting user count", ex);
            }
        }

        /// <summary>
        /// Gets recently created users
        /// Demonstrates ordering and limiting
        /// </summary>
        /// <param name="count">Number of recent users to retrieve</param>
        /// <returns>List of recent users</returns>
        public async Task<List<User>> GetRecentUsersAsync(int count = 10)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Posts)
                    .OrderByDescending(u => u.CreatedAt)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error retrieving recent users", ex);
            }
        }

        /// <summary>
        /// Applies dynamic sorting to user query
        /// Demonstrates dynamic LINQ ordering
        /// </summary>
        /// <param name="query">User query to sort</param>
        /// <param name="sortBy">Field to sort by</param>
        /// <param name="sortDirection">Sort direction</param>
        /// <returns>Sorted query</returns>
        private static IQueryable<User> ApplySorting(IQueryable<User> query, string sortBy, string sortDirection)
        {
            var isDescending = sortDirection.ToLower() == "desc";

            return sortBy.ToLower() switch
            {
                "id" => isDescending ? query.OrderByDescending(u => u.Id) : query.OrderBy(u => u.Id),
                "name" => isDescending ? query.OrderByDescending(u => u.Name) : query.OrderBy(u => u.Name),
                "email" => isDescending ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
                "createdat" => isDescending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
                "updatedat" => isDescending ? query.OrderByDescending(u => u.UpdatedAt) : query.OrderBy(u => u.UpdatedAt),
                "role" => isDescending ? query.OrderByDescending(u => u.Role) : query.OrderBy(u => u.Role),
                _ => isDescending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt)
            };
        }
    }
}