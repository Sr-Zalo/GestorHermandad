public static class UsersStore
{
    public static readonly List<(string User, string Password)> Users = new()
    {
        ("admin", "admin123"),
        ("test", "test123")
    };
}
