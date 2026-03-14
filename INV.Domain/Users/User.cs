namespace INV.Domain.Users;

public class User
{
    public Guid Id { get; set; }
    public string? Email { get; set; }
    public string? FullName { get; set; }
    public string? Function { get; set; }
    public string? Departement { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Password { get; set; }
    public DateTime CreateAt { get; set; }
    public Guid CreatedBy { get; set; }
}
