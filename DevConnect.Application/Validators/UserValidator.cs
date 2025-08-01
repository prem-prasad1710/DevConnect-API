using DevConnect.Application.DTOs;
using DevConnect.Domain.Enums;

namespace DevConnect.Application.Validators
{
    /// <summary>
    /// Validator class for User-related DTOs
    /// This demonstrates:
    /// - Custom validation logic beyond data annotations
    /// - Business rule validation
    /// - Validation result patterns
    /// - Separation of validation concerns
    /// </summary>
    public class UserValidator
    {
        /// <summary>
        /// Validates a CreateUserDto for user creation
        /// Demonstrates comprehensive validation with business rules
        /// </summary>
        /// <param name="dto">The DTO to validate</param>
        /// <returns>Validation result with errors if any</returns>
        public static ValidationResult ValidateCreateUser(CreateUserDto dto)
        {
            var result = new ValidationResult();

            if (dto == null)
            {
                result.AddError("User data is required");
                return result;
            }

            // Name validation
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                result.AddError("Name is required");
            }
            else if (dto.Name.Trim().Length < 2)
            {
                result.AddError("Name must be at least 2 characters long");
            }
            else if (dto.Name.Trim().Length > 100)
            {
                result.AddError("Name cannot exceed 100 characters");
            }
            else if (ContainsInvalidCharacters(dto.Name))
            {
                result.AddError("Name contains invalid characters");
            }

            // Email validation
            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                result.AddError("Email is required");
            }
            else if (!IsValidEmail(dto.Email))
            {
                result.AddError("Please provide a valid email address");
            }
            else if (dto.Email.Length > 255)
            {
                result.AddError("Email cannot exceed 255 characters");
            }

            // Bio validation
            if (!string.IsNullOrEmpty(dto.Bio) && dto.Bio.Length > 500)
            {
                result.AddError("Bio cannot exceed 500 characters");
            }

            // Role validation
            if (dto.Role.HasValue && !Enum.IsDefined(typeof(UserRole), dto.Role.Value))
            {
                result.AddError("Invalid role specified");
            }

            return result;
        }

        /// <summary>
        /// Validates an UpdateUserDto for user updates
        /// </summary>
        /// <param name="dto">The DTO to validate</param>
        /// <returns>Validation result</returns>
        public static ValidationResult ValidateUpdateUser(UpdateUserDto dto)
        {
            var result = new ValidationResult();

            if (dto == null)
            {
                result.AddError("User data is required");
                return result;
            }

            // Name validation
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                result.AddError("Name is required");
            }
            else if (dto.Name.Trim().Length < 2)
            {
                result.AddError("Name must be at least 2 characters long");
            }
            else if (dto.Name.Trim().Length > 100)
            {
                result.AddError("Name cannot exceed 100 characters");
            }
            else if (ContainsInvalidCharacters(dto.Name))
            {
                result.AddError("Name contains invalid characters");
            }

            // Bio validation
            if (!string.IsNullOrEmpty(dto.Bio) && dto.Bio.Length > 500)
            {
                result.AddError("Bio cannot exceed 500 characters");
            }

            return result;
        }

        /// <summary>
        /// Validates a UserSearchDto for search operations
        /// </summary>
        /// <param name="dto">The search DTO to validate</param>
        /// <returns>Validation result</returns>
        public static ValidationResult ValidateUserSearch(UserSearchDto dto)
        {
            var result = new ValidationResult();

            if (dto == null)
            {
                result.AddError("Search parameters are required");
                return result;
            }

            // Page validation
            if (dto.Page < 1)
            {
                result.AddError("Page must be greater than 0");
            }

            // PageSize validation
            if (dto.PageSize < 1 || dto.PageSize > 100)
            {
                result.AddError("Page size must be between 1 and 100");
            }

            // Role validation
            if (dto.Role.HasValue && !Enum.IsDefined(typeof(UserRole), dto.Role.Value))
            {
                result.AddError("Invalid role specified for filtering");
            }

            // SortBy validation
            var validSortFields = new[] { "Id", "Name", "Email", "CreatedAt", "UpdatedAt" };
            if (!string.IsNullOrEmpty(dto.SortBy) && 
                !validSortFields.Contains(dto.SortBy, StringComparer.OrdinalIgnoreCase))
            {
                result.AddError($"Invalid sort field. Allowed values: {string.Join(", ", validSortFields)}");
            }

            // SortDirection validation
            var validSortDirections = new[] { "asc", "desc" };
            if (!string.IsNullOrEmpty(dto.SortDirection) && 
                !validSortDirections.Contains(dto.SortDirection, StringComparer.OrdinalIgnoreCase))
            {
                result.AddError("Invalid sort direction. Allowed values: asc, desc");
            }

            return result;
        }

        /// <summary>
        /// Validates role change operations
        /// </summary>
        /// <param name="dto">Role change DTO</param>
        /// <param name="currentUserRole">Role of the user making the change</param>
        /// <returns>Validation result</returns>
        public static ValidationResult ValidateRoleChange(ChangeUserRoleDto dto, UserRole currentUserRole)
        {
            var result = new ValidationResult();

            if (dto == null)
            {
                result.AddError("Role change data is required");
                return result;
            }

            // Validate the new role exists
            if (!Enum.IsDefined(typeof(UserRole), dto.NewRole))
            {
                result.AddError("Invalid role specified");
                return result;
            }

            // Business rule: Only admins can assign admin roles
            if (dto.NewRole == UserRole.Admin && currentUserRole != UserRole.Admin)
            {
                result.AddError("Only administrators can assign admin roles");
            }

            // Business rule: Only admins and moderators can assign moderator roles
            if (dto.NewRole == UserRole.Moderator && 
                currentUserRole != UserRole.Admin && 
                currentUserRole != UserRole.Moderator)
            {
                result.AddError("Only administrators and moderators can assign moderator roles");
            }

            return result;
        }

        /// <summary>
        /// Validates email format using basic regex
        /// Demonstrates custom validation helper methods
        /// </summary>
        /// <param name="email">Email to validate</param>
        /// <returns>True if email format is valid</returns>
        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Simple email validation - in production, use more robust validation
                var emailRegex = new System.Text.RegularExpressions.Regex(
                    @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
                return emailRegex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if name contains invalid characters
        /// Demonstrates business rule validation
        /// </summary>
        /// <param name="name">Name to check</param>
        /// <returns>True if name contains invalid characters</returns>
        private static bool ContainsInvalidCharacters(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;

            // Define invalid characters for names
            var invalidChars = new[] { '<', '>', '"', '&', '\\', '/', '|', '*', '?', ':' };
            return name.Any(c => invalidChars.Contains(c));
        }
    }

    /// <summary>
    /// Validation result class to hold validation outcomes
    /// Demonstrates result pattern for validation
    /// </summary>
    public class ValidationResult
    {
        /// <summary>
        /// List of validation error messages
        /// </summary>
        public List<string> Errors { get; private set; } = new();

        /// <summary>
        /// Indicates if validation passed (no errors)
        /// </summary>
        public bool IsValid => !Errors.Any();

        /// <summary>
        /// Adds an error message to the validation result
        /// </summary>
        /// <param name="error">Error message to add</param>
        public void AddError(string error)
        {
            if (!string.IsNullOrWhiteSpace(error))
            {
                Errors.Add(error);
            }
        }

        /// <summary>
        /// Adds multiple error messages
        /// </summary>
        /// <param name="errors">Collection of error messages</param>
        public void AddErrors(IEnumerable<string> errors)
        {
            if (errors != null)
            {
                foreach (var error in errors.Where(e => !string.IsNullOrWhiteSpace(e)))
                {
                    Errors.Add(error);
                }
            }
        }

        /// <summary>
        /// Gets the first error message (if any)
        /// </summary>
        /// <returns>First error message or empty string</returns>
        public string GetFirstError()
        {
            return Errors.FirstOrDefault() ?? string.Empty;
        }

        /// <summary>
        /// Gets all errors as a single concatenated string
        /// </summary>
        /// <param name="separator">Separator between error messages</param>
        /// <returns>All errors as a single string</returns>
        public string GetAllErrors(string separator = "; ")
        {
            return string.Join(separator, Errors);
        }
    }
}