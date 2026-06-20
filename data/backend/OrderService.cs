namespace Commerce.Api.Services;

public class OrderService
{
    private readonly DiscountService _discountService;
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        DiscountService discountService,
        IOrderRepository orderRepository,
        ILogger<OrderService> logger)
    {
        _discountService = discountService;
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task<OrderDto?> GetOrderAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _orderRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var subtotal = request.Items.Sum(i => i.UnitPrice * i.Quantity);
        var order = new OrderDto
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            Status = "Draft",
            Subtotal = subtotal,
            DiscountAmount = 0,
            TotalAmount = subtotal
        };

        await _orderRepository.InsertAsync(order, cancellationToken);
        return order;
    }

    public async Task<OrderDto> RecalculateTotals(Guid orderId, string? promoCode, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new InvalidOperationException($"Order {orderId} not found.");

        if (order.DiscountApplied && string.IsNullOrEmpty(promoCode))
        {
            _logger.LogWarning("Discount already applied for order {OrderId}", orderId);
            return order;
        }

        var discountResult = await _discountService.ApplyDiscountAsync(order, promoCode, cancellationToken);
        order.DiscountAmount = discountResult.DiscountAmount;
        order.TotalAmount = order.Subtotal - order.DiscountAmount;
        order.DiscountApplied = discountResult.Applied;

        await _orderRepository.UpdateAsync(order, cancellationToken);
        return order;
    }
}

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public bool DiscountApplied { get; set; }
}

public interface IOrderRepository
{
    Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task InsertAsync(OrderDto order, CancellationToken cancellationToken);
    Task UpdateAsync(OrderDto order, CancellationToken cancellationToken);
}
