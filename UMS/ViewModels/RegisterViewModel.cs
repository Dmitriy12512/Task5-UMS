using System.ComponentModel.DataAnnotations;
namespace UMS.ViewModels;

public class RegisterViewModel
{
    [Required]
    [StringLength(70, MinimumLength = 2, ErrorMessage = "Please, enter a valid name")]
    [Display(Name = "Name")]
    public string Name { get; set; } = null!;

    public string? Position { get; set; }

    [Required]
    [EmailAddress(ErrorMessage = "Please, enter a valid email address")]
    [Display(Name = "Email")]
    public string Email { get; set; } = null!;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = null!;
}