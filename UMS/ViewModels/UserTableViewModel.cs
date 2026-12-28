using UMS.Models;

namespace UMS.ViewModels;

public class UsersTableViewModel
{
    public List<User> Users { get; set; } = [];
    public string Sort { get; set; } = "lastlogin";
    public string SortDir { get; set; } = "desc";
    public string? Filter { get; set; }
}