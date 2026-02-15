namespace ApiAlunos.Authorization
{
    /// <summary>
    /// Defines the mapping between application roles and their
    /// corresponding permission claims.
    /// </summary>
    /// <remarks>
    /// Used to assign permission-based claims during role creation
    /// or token generation.
    /// </remarks>

    public static class RolePermissionMap
    {
        public static readonly Dictionary<string, string[]> Map = new()
        {
            ["User"] = new[]
            {
            "students.read"
        },
            ["Admin"] = new[]
            {
            "students.read",
            "students.create",
            "students.update",
            "students.delete"
        },
            ["AuthAdmin"] = new[]
        {
            "roles.create",
            "roles.assign",
            "auth.revoke"
        }
        };
    }

}
