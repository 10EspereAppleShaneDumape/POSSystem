using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace POSSystem1.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public UserType UserType { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public enum UserType
{
    Admin,
    Cashier,
    Staff
}
