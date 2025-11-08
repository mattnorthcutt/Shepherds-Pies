using System.ComponentModel.DataAnnotations;

namespace ShepherdsPies.Models.DTOs;

public class RegistrationDTO
{
    [Required]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; }

    [Required]
    [MaxLength(50, ErrorMessage = "Username must be less than 50 characters")]
    public string UserName { get; set; }

    [Required]
    public string Password { get; set; }

    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    [Required]
    public string Address { get; set; }

}
