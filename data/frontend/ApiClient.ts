const API_BASE = process.env.REACT_APP_API_URL ?? 'http://localhost:5000';

export interface OrderResponse {
  id: string;
  subtotal: number;
  discountAmount: number;
  totalAmount: number;
}

export const ApiClient = {
  async getOrder(orderId: string): Promise<OrderResponse> {
    const response = await fetch(`${API_BASE}/api/orders/${orderId}`);
    if (!response.ok) throw new Error('Failed to fetch order');
    return response.json();
  },

  async applyDiscount(orderId: string, promoCode: string): Promise<OrderResponse> {
    const response = await fetch(`${API_BASE}/api/orders/${orderId}/apply-discount`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ promoCode }),
    });
    if (!response.ok) throw new Error('Failed to apply discount');
    return response.json();
  },

  async submitOrder(orderId: string): Promise<void> {
    const response = await fetch(`${API_BASE}/api/orders/${orderId}/submit`, {
      method: 'POST',
    });
    if (!response.ok) throw new Error('Failed to submit order');
  },
};
