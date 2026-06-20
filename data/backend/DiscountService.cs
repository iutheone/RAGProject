namespace Commerce.Api.Services;

public class DiscountService
{
    private const decimal MinimumSubtotal = 50m;
    private readonly ILoyaltyRepository _loyaltyRepository;
    private readonly IDiscountAuditRepository _discountAuditRepository;
    private readonly ILogger<DiscountService> _logger;

    public DiscountService(
        ILoyaltyRepository loyaltyRepository,
        IDiscountAuditRepository discountAuditRepository,
        ILogger<DiscountService> logger)
    {
        _loyaltyRepository = loyaltyRepository;
        _discountAuditRepository = discountAuditRepository;
        _logger = logger;
    }

    public async Task<DiscountResult> ApplyDiscountAsync(OrderDto order, string? promoCode, CancellationToken cancellationToken)
    {
        var tier = await _loyaltyRepository.GetTierAsync(order.CustomerId, cancellationToken);
        var isGold = tier?.Name == "Gold";

        if (order.Subtotal < MinimumSubtotal && !isGold)
        {
            _logger.LogInformation("Order {OrderId} ineligible: subtotal below minimum", order.Id);
            return DiscountResult.None();
        }

        decimal discount = 0;

        if (!string.IsNullOrWhiteSpace(promoCode))
        {
            discount = promoCode.ToUpperInvariant() switch
            {
                "WELCOME10" => Math.Round(order.Subtotal * 0.10m, 2),
                "SAVE5" when order.Subtotal >= 100 => 5m,
                _ => 0m
            };
        }
        else if (isGold)
        {
            discount = Math.Round(order.Subtotal * 0.05m, 2);
        }

        if (discount > 0)
        {
            await _discountAuditRepository.LogAsync(order.Id, promoCode, discount, cancellationToken);
        }

        return new DiscountResult(discount, discount > 0);
    }
}

public record DiscountResult(decimal DiscountAmount, bool Applied)
{
    public static DiscountResult None() => new(0, false);
}

public interface ILoyaltyRepository
{
    Task<LoyaltyTierDto?> GetTierAsync(Guid customerId, CancellationToken cancellationToken);
}

public interface IDiscountAuditRepository
{
    Task LogAsync(Guid orderId, string? promoCode, decimal amount, CancellationToken cancellationToken);
}

public class LoyaltyTierDto
{
    public string Name { get; set; } = string.Empty;
}
