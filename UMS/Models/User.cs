namespace UMS.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Position { get; set; }
    public string Email { get; set; } = null!;
    public string PHash { get; set; } = null!;
    public Status Status { get; set; } = Status.Unverified;
    public string? EVToken { get; set; }
    public DateTime? LastLogin { get; set; }
    
}