namespace DemoApp.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "user";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Salary { get; set; } = "";
    public string Notes { get; set; } = "";
}

public static class UserStore
{
    public static List<User> Users { get; } = new()
    {
        new User { Id = 1, Username = "employee1", Password = "password1", Role = "user", FullName = "employee1", Email = "employee1@corp.local", Salary = "$72,000", Notes = "Regular employee. Access: Level 1." },
        new User { Id = 2, Username = "employee2", Password = "password2", Role = "user", FullName = "employee2", Email = "employee2@corp.local", Salary = "$68,500", Notes = "Regular employee. Access: Level 1." },
        new User { Id = 3, Username = "employee3", Password = "password3", Role = "user", FullName = "employee3", Email = "employee3@corp.local", Salary = "$81,000", Notes = "Senior analyst. Access: Level 2." },
        new User { Id = 4, Username = "admin", Password = "admin", Role = "admin", FullName = "Administrator", Email = "admin@corp.local", Salary = "$120,000", Notes = "ADMIN ACCOUNT. Full system access." }
    };
}
