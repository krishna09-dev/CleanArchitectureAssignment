using CleanArchitectureAssignment.Application.DTOs.OrderItems;
using CleanArchitectureAssignment.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureAssignment.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderItemsController : ControllerBase
{
    private readonly IOrderItemService _orderItemService;

    public OrderItemsController(IOrderItemService orderItemService)
    {
        _orderItemService = orderItemService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _orderItemService.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _orderItemService.GetByIdAsync(id);
        if (item == null) return NotFound();

        return Ok(item);
    }

    [HttpGet("order/{orderId:int}")]
    public async Task<IActionResult> GetByOrderId(int orderId)
    {
        var items = await _orderItemService.GetByOrderIdAsync(orderId);
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderItemDto dto)
    {
        var created = await _orderItemService.CreateAsync(dto);
        if (created == null) return BadRequest("Order not found.");

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderItemDto dto)
    {
        var updated = await _orderItemService.UpdateAsync(id, dto);
        if (!updated) return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _orderItemService.DeleteAsync(id);
        if (!deleted) return NotFound();

        return NoContent();
    }
}