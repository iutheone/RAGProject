# Discount Architecture

## Overview

The discount subsystem applies promotional and loyalty-based price reductions during order checkout. It spans backend services, API controllers, React pages, and SQL schema for persistence.

## Components

| Layer | Component | Responsibility |
|-------|-----------|----------------|
| Backend | `DiscountService` | Evaluates eligibility and computes discount amount |
| Backend | `OrderService` | Orchestrates order totals and calls `DiscountService` |
| Backend | `OrderController` | REST endpoints for order and discount operations |
| Frontend | `CheckoutPage` | Initiates discount application at checkout |
| Frontend | `OrderPage` | Displays order summary and discount breakdown |
| Frontend | `ApiClient` | HTTP client wrapping order/discount API calls |
| Database | `Orders`, `Discounts`, `LoyaltyTiers` | Persist order state and discount audit trail |

## Flow

1. User reaches checkout → `CheckoutPage` calls `ApiClient.applyDiscount(orderId)`
2. `OrderController` receives request → delegates to `OrderService.RecalculateTotals`
3. `OrderService` invokes `DiscountService.ApplyDiscountAsync`
4. `DiscountService` reads loyalty tier from DB, validates promo code, returns adjusted total
5. Response rendered on `OrderPage` and `CheckoutPage`

## Eligibility Rules

- Minimum order subtotal $50 (waived for Gold loyalty tier)
- Promo codes: `WELCOME10` (10% first order), `SAVE5` ($5 off orders over $100)
- Discounts are mutually exclusive unless tier-based stacking is enabled (future)

## Impact Considerations

Changes to `DiscountService` affect:
- `OrderService` (direct dependency)
- `OrderController` (indirect via OrderService)
- `CheckoutPage`, `OrderPage`, `ApiClient` (API contract)
- `Discounts` and `Orders` tables (schema migrations)

Introduced in ticket **1001**.
