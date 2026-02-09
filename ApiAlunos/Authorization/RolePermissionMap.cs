namespace ApiAlunos.Authorization
{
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
