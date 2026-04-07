using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureAssignment.Application.DTOs.OrderItems;

public class CreateOrderItemDto
{
    [Required]
    public int OrderId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }
}