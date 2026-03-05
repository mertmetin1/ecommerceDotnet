using System.Security.Claims;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Features.Orders.Commands;
using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Application.Features.Orders.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/v1")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize]
    [HttpPost("orders")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var userId = GetUserId();
        await _mediator.Send(new CreateOrderCommand(userId, dto));
        return StatusCode(201, new { message = "Sipariş oluşturuldu." });
    }

    [Authorize]
    [HttpGet("orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = GetUserId();
        var result = await _mediator.Send(new GetMyOrdersQuery(userId));
        return Ok(result);
    }

    [Authorize]
    [HttpGet("orders/{id:int}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var userId = GetUserId();
        var isAdmin = User.IsInRole("Admin");
        var result = await _mediator.Send(new GetOrderByIdQuery(userId, id, isAdmin));
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/orders")]
    public async Task<IActionResult> GetAllOrders()
    {
        var result = await _mediator.Send(new GetAllOrdersQuery());
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("admin/orders/{id:int}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        await _mediator.Send(new UpdateOrderStatusCommand(id, dto));
        return NoContent();
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedException("Geçersiz kullanıcı bilgisi.");

        return userId;
    }
}