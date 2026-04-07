using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureAssignment.Application.DTOs.Customers;

public class UpdateCustomerDto
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
}