import { useEffect, useState } from 'react';
import { ApiClient } from './ApiClient';

interface OrderSummary {
  id: string;
  subtotal: number;
  discountAmount: number;
  totalAmount: number;
}

interface OrderPageProps {
  orderId: string;
}

export function OrderPage({ orderId }: OrderPageProps) {
  const [order, setOrder] = useState<OrderSummary | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    ApiClient.getOrder(orderId)
      .then(setOrder)
      .finally(() => setLoading(false));
  }, [orderId]);

  if (loading) return <div>Loading order...</div>;
  if (!order) return <div>Order not found</div>;

  return (
    <div className="order-page">
      <h1>Order Summary</h1>
      <p>Subtotal: ${order.subtotal.toFixed(2)}</p>
      <p>Discount: -${order.discountAmount.toFixed(2)}</p>
      <p><strong>Total: ${order.totalAmount.toFixed(2)}</strong></p>
    </div>
  );
}

export default OrderPage;
