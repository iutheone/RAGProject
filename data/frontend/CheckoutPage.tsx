import { useState } from 'react';
import { ApiClient } from './ApiClient';

interface CheckoutPageProps {
  orderId: string;
}

export function CheckoutPage({ orderId }: CheckoutPageProps) {
  const [promoCode, setPromoCode] = useState('');
  const [total, setTotal] = useState<number | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const handleApplyDiscount = async () => {
    const result = await ApiClient.applyDiscount(orderId, promoCode);
    setTotal(result.totalAmount);
  };

  const handleSubmit = async () => {
    setSubmitting(true);
    try {
      await ApiClient.submitOrder(orderId);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="checkout-page">
      <h1>Checkout</h1>
      <input
        value={promoCode}
        onChange={(e) => setPromoCode(e.target.value)}
        placeholder="Promo code"
      />
      <button onClick={handleApplyDiscount}>Apply Discount</button>
      {total !== null && <p>Total after discount: ${total.toFixed(2)}</p>}
      <button onClick={handleSubmit} disabled={submitting}>
        Place Order
      </button>
    </div>
  );
}

export default CheckoutPage;
