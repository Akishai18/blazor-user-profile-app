using System.ComponentModel.DataAnnotations;

namespace BtnxApp.Models;

public class User
{
    [Required(ErrorMessage = "ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "ID must be a number greater than 0")]
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Last name is required")]
    public string LastName { get; set; } = "";
    
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Phone number is required")]
    public string PhoneNumber { get; set; } = "";
}
