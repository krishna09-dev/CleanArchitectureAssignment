using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureAssignment.Application.DTOs.Orders;

public class UpdateOrderDto
{
    [Required]
    public int CustomerId { get; set; }

    [Required]
    public DateTime OrderDate { get; set; }

    [Range(0, double.MaxValue)]
    public decimal TotalAmount { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = string.Empty;
}