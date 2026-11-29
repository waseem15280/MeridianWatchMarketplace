import { request } from './client';
import { UserAccount, SellerReview } from '../../types';

export const sellerHubApi = {
  // GET /api/seller-hub/profiles
  getProfiles: async (): Promise<UserAccount[]> => {
    return request<UserAccount[]>('/api/seller-hub/profiles');
  },

  // GET /api/seller-hub/profiles/{userId}
  getProfileById: async (userId: string | number): Promise<UserAccount> => {
    return request<UserAccount>(`/api/seller-hub/profiles/${encodeURIComponent(userId)}`);
  },

  // PUT /api/seller-hub/profiles/{userId}
  updateProfile: async (userId: string | number, updates: Partial<UserAccount>): Promise<UserAccount> => {
    return request<UserAccount>(`/api/seller-hub/profiles/${encodeURIComponent(userId)}`, {
      method: 'PUT',
      body: JSON.stringify(updates)
    });
  },

  // GET /api/seller-hub/reviews?sellerId={sellerId}
  getReviews: async (sellerId?: string): Promise<SellerReview[]> => {
    const endpoint = sellerId ? `/api/seller-hub/reviews?sellerId=${encodeURIComponent(sellerId)}` : '/api/seller-hub/reviews';
    return request<SellerReview[]>(endpoint);
  },

  // POST /api/seller-hub/reviews
  addReview: async (review: Partial<SellerReview>): Promise<SellerReview> => {
    return request<SellerReview>('/api/seller-hub/reviews', {
      method: 'POST',
      body: JSON.stringify(review)
    });
  },

  // POST /api/seller-hub/reviews/{reviewId}/reply
  replyToReview: async (reviewId: string | number, sellerReply: string): Promise<SellerReview> => {
    return request<SellerReview>(`/api/seller-hub/reviews/${encodeURIComponent(reviewId)}/reply`, {
      method: 'POST',
      body: JSON.stringify({ sellerReply })
    });
  }
};

