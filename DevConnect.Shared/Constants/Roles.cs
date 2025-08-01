namespace DevConnect.Shared.Constants
{
    /// <summary>
    /// Static class containing role-related constants
    /// This demonstrates:
    /// - Constants pattern for maintaining string literals
    /// - Static classes for utility constants
    /// - Consistent role naming across the application
    /// </summary>
    public static class Roles
    {
        /// <summary>
        /// Standard user role - basic permissions
        /// </summary>
        public const string User = "User";

        /// <summary>
        /// Moderator role - can moderate content
        /// </summary>
        public const string Moderator = "Moderator";

        /// <summary>
        /// Administrator role - full system access
        /// </summary>
        public const string Admin = "Admin";

        /// <summary>
        /// Gets all available roles as a list
        /// Useful for validation and UI dropdowns
        /// </summary>
        /// <returns>List of all role names</returns>
        public static List<string> GetAllRoles()
        {
            return new List<string> { User, Moderator, Admin };
        }

        /// <summary>
        /// Checks if a role string is valid
        /// Demonstrates validation helper methods
        /// </summary>
        /// <param name="role">Role string to validate</param>
        /// <returns>True if role is valid, false otherwise</returns>
        public static bool IsValidRole(string role)
        {
            return GetAllRoles().Contains(role, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets roles that can perform moderation
        /// Demonstrates business logic in constants
        /// </summary>
        /// <returns>List of moderator-level roles</returns>
        public static List<string> GetModerationRoles()
        {
            return new List<string> { Moderator, Admin };
        }

        /// <summary>
        /// Gets administrative roles
        /// </summary>
        /// <returns>List of admin-level roles</returns>
        public static List<string> GetAdminRoles()
        {
            return new List<string> { Admin };
        }
    }
}