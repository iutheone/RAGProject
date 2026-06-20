using Microsoft.AspNetCore.Mvc;

namespace Commerce.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;
    private readonly ILogger<OrderController> _logger;

    public OrderController(OrderService orderService, ILogger<OrderController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken cancellationToken)
    {
        var order = await _orderService.GetOrderAsync(id, cancellationToken);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var order = await _orderService.CreateOrderAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    [HttpPost("{id:guid}/apply-discount")]
    public async Task<IActionResult> ApplyDiscount(Guid id, [FromBody] ApplyDiscountRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Applying discount to order {OrderId} with promo {PromoCode}", id, request.PromoCode);
        var result = await _orderService.RecalculateTotals(id, request.PromoCode, cancellationToken);
        return Ok(result);
    }
}

public record CreateOrderRequest(Guid CustomerId, IReadOnlyList<OrderLineItem> Items);
public record ApplyDiscountRequest(string? PromoCode);
public record OrderLineItem(string Sku, int Quantity, decimal UnitPrice);
