import { request } from './client';
import { OrderTransaction } from '../../types';

export const customerOrdersApi = {
  // GET /api/customer-orders?userId={userId}&role={role}
  getOrders: async (userId?: string, role?: 'buyer' | 'seller'): Promise<OrderTransaction[]> => {
    const params = new URLSearchParams();
    if (userId) params.append('userId', userId);
    if (role) params.append('role', role);

    const queryString = params.toString();
    const endpoint = queryString ? `/api/customer-orders?${queryString}` : '/api/customer-orders';
    return request<OrderTransaction[]>(endpoint);
  },

  // GET /api/customer-orders/{id}
  getOrderById: async (id: string | number): Promise<OrderTransaction> => {
    return request<OrderTransaction>(`/api/customer-orders/${encodeURIComponent(id)}`);
  },

  // POST /api/customer-orders (Checkout)
  createOrder: async (data: {
    listingId: string | number;
    watchModel: string;
    watchBrand: string;
    watchReference: string;
    watchImage: string;
    buyerId?: string;
    buyerName?: string;
    sellerId: string;
    sellerName: string;
    price: number;
    shippingFee: number;
    shippingAddress: string;
    paymentMethod?: string;
  }): Promise<OrderTransaction> => {
    return request<OrderTransaction>('/api/customer-orders', {
      method: 'POST',
      body: JSON.stringify(data)
    });
  },

  // PATCH /api/customer-orders/{id}/status
  updateOrderStatus: async (id: string | number, status: OrderTransaction['status'], trackingNumber?: string): Promise<OrderTransaction> => {
    return request<OrderTransaction>(`/api/customer-orders/${encodeURIComponent(id)}/status`, {
      method: 'PATCH',
      body: JSON.stringify({ status, trackingNumber })
    });
  }
};

