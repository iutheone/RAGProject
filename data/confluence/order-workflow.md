# Order Workflow

## Lifecycle

Orders progress through: **Draft → Submitted → Paid → Fulfilled**.

## Backend Flow

```
OrderController.CreateOrder()
  → OrderService.CreateOrderAsync()
    → INSERT Orders

OrderController.ApplyDiscount(orderId)
  → OrderService.RecalculateTotals(orderId)
    → DiscountService.ApplyDiscountAsync(order)
      → SELECT LoyaltyTiers, Discounts
    → UPDATE Orders SET TotalAmount, DiscountAmount
```

## Frontend Flow

- **OrderPage**: Lists line items, subtotal, discount, and final total. Fetches order via `ApiClient.getOrder`.
- **CheckoutPage**: Final review before payment. Calls `ApiClient.applyDiscount` then `ApiClient.submitOrder`.

## Database Tables

- `Orders` — header: CustomerId, Status, Subtotal, DiscountAmount, TotalAmount
- `OrderItems` — line items linked to Orders
- `Discounts` — audit log of applied discounts per order
- `LoyaltyTiers` — customer tier (Bronze, Silver, Gold)

## Related Tickets

- Ticket 1001: Discount eligibility implementation
- Ticket 1002: Double-discount regression fix
