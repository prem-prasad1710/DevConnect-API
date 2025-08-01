namespace DevConnect.Domain.Enums
{
    /// <summary>
    /// Enum representing different user roles in the DevConnect application
    /// This demonstrates the use of enums in C# for defining fixed sets of constants
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Regular user with basic permissions
        /// </summary>
        User = 1,

        /// <summary>
        /// Moderator with elevated permissions to manage content
        /// </summary>
        Moderator = 2,

        /// <summary>
        /// Administrator with full system access
        /// </summary>
        Admin = 3
    }
}