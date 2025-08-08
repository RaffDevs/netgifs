using System.ComponentModel.DataAnnotations;

namespace NetGifs.Application.Models.Account.InputModels;

public class RegisterInputModel
{
    [Required(ErrorMessage = "Email is required!")]
    [EmailAddress(ErrorMessage = "Email is invalid!")]
    public string Email { get; init; } = string.Empty;
    
    [Required(ErrorMessage = "Password is required!")]
    [Length(minimumLength: 6, maximumLength: 100, ErrorMessage = "Password must be between 6 and 100 characters!")]
    public string Password { get; init; } = string.Empty;
    
    [Display(Name = "Confirm Password")]
    [Required(ErrorMessage = "Confirm your password!")]
    [Compare("Password", ErrorMessage = "Passwords do not match!")]
    public string ConfirmPassword { get; init; } = string.Empty;
}