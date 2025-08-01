namespace DevConnect.Shared.Helpers
{
    /// <summary>
    /// Helper class for creating standardized API responses
    /// This demonstrates:
    /// - Response pattern for consistent API returns
    /// - Generic types for flexible response handling
    /// - Static helper methods
    /// - Error handling patterns
    /// </summary>
    
    /// <summary>
    /// Generic API response wrapper
    /// Provides consistent structure for all API responses
    /// </summary>
    /// <typeparam name="T">Type of data being returned</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indicates if the operation was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Human-readable message about the operation
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// The actual data payload (null if operation failed)
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// List of error messages (populated when Success = false)
        /// </summary>
        public List<string> Errors { get; set; } = new();

        /// <summary>
        /// Timestamp of the response
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Optional metadata (pagination info, etc.)
        /// </summary>
        public object? Metadata { get; set; }
    }

    /// <summary>
    /// Static helper class for creating API responses
    /// Demonstrates factory pattern for response creation
    /// </summary>
    public static class ResponseHelper
    {
        /// <summary>
        /// Creates a successful response with data
        /// </summary>
        /// <typeparam name="T">Type of data</typeparam>
        /// <param name="data">The data to return</param>
        /// <param name="message">Optional success message</param>
        /// <param name="metadata">Optional metadata</param>
        /// <returns>Success response</returns>
        public static ApiResponse<T> Success<T>(T data, string message = "Operation completed successfully", object? metadata = null)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Metadata = metadata
            };
        }

        /// <summary>
        /// Creates a successful response without data
        /// Useful for operations like delete, update where you don't return data
        /// </summary>
        /// <param name="message">Success message</param>
        /// <returns>Success response without data</returns>
        public static ApiResponse<object> Success(string message = "Operation completed successfully")
        {
            return new ApiResponse<object>
            {
                Success = true,
                Message = message,
                Data = null
            };
        }

        /// <summary>
        /// Creates an error response with a single error message
        /// </summary>
        /// <typeparam name="T">Type of data (will be null)</typeparam>
        /// <param name="message">Error message</param>
        /// <param name="error">Specific error detail</param>
        /// <returns>Error response</returns>
        public static ApiResponse<T> Error<T>(string message, string? error = null)
        {
            var response = new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default(T)
            };

            if (!string.IsNullOrEmpty(error))
            {
                response.Errors.Add(error);
            }

            return response;
        }

        /// <summary>
        /// Creates an error response with multiple error messages
        /// Useful for validation errors
        /// </summary>
        /// <typeparam name="T">Type of data (will be null)</typeparam>
        /// <param name="message">Main error message</param>
        /// <param name="errors">List of specific errors</param>
        /// <returns>Error response with multiple errors</returns>
        public static ApiResponse<T> Error<T>(string message, List<string> errors)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default(T),
                Errors = errors ?? new List<string>()
            };
        }

        /// <summary>
        /// Creates a validation error response
        /// Specifically for input validation failures
        /// </summary>
        /// <typeparam name="T">Type of data (will be null)</typeparam>
        /// <param name="errors">Validation error messages</param>
        /// <returns>Validation error response</returns>
        public static ApiResponse<T> ValidationError<T>(List<string> errors)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = "Validation failed",
                Data = default(T),
                Errors = errors ?? new List<string>()
            };
        }

        /// <summary>
        /// Creates a not found error response
        /// For when requested resources don't exist
        /// </summary>
        /// <typeparam name="T">Type of data (will be null)</typeparam>
        /// <param name="resourceName">Name of the resource that wasn't found</param>
        /// <param name="resourceId">ID of the resource that wasn't found</param>
        /// <returns>Not found error response</returns>
        public static ApiResponse<T> NotFound<T>(string resourceName = "Resource", object? resourceId = null)
        {
            var message = resourceId != null 
                ? $"{resourceName} with ID '{resourceId}' was not found"
                : $"{resourceName} was not found";

            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default(T),
                Errors = new List<string> { message }
            };
        }

        /// <summary>
        /// Creates an unauthorized error response
        /// For authentication/authorization failures
        /// </summary>
        /// <typeparam name="T">Type of data (will be null)</typeparam>
        /// <param name="message">Specific unauthorized message</param>
        /// <returns>Unauthorized error response</returns>
        public static ApiResponse<T> Unauthorized<T>(string message = "Unauthorized access")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default(T),
                Errors = new List<string> { message }
            };
        }

        /// <summary>
        /// Creates a forbidden error response
        /// For when user is authenticated but lacks permissions
        /// </summary>
        /// <typeparam name="T">Type of data (will be null)</typeparam>
        /// <param name="message">Specific forbidden message</param>
        /// <returns>Forbidden error response</returns>
        public static ApiResponse<T> Forbidden<T>(string message = "Access forbidden")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default(T),
                Errors = new List<string> { message }
            };
        }

        /// <summary>
        /// Creates a paginated success response
        /// Specifically for paginated data with metadata
        /// </summary>
        /// <typeparam name="T">Type of data collection</typeparam>
        /// <param name="data">The paginated data</param>
        /// <param name="totalCount">Total number of items</param>
        /// <param name="page">Current page number</param>
        /// <param name="pageSize">Items per page</param>
        /// <param name="message">Optional success message</param>
        /// <returns>Paginated success response</returns>
        public static ApiResponse<T> SuccessPaginated<T>(
            T data, 
            int totalCount, 
            int page, 
            int pageSize, 
            string message = "Data retrieved successfully")
        {
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            
            var metadata = new
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages,
                HasPreviousPage = page > 1,
                HasNextPage = page < totalPages
            };

            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Metadata = metadata
            };
        }
    }
}