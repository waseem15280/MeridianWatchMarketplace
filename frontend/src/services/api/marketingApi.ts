import { request } from './client';

export interface MarketingContentItem {
  id: number;
  sellerId: number;
  listingId?: number | null;
  watchBrand: string;
  watchModel: string;
  platform: string;
  contentType: string;
  headline: string;
  caption: string;
  hashtags: string;
  callToAction: string;
  imageIdea?: string | null;
  productUrl?: string | null;
  status: 'Draft' | 'Approved' | 'Rejected' | 'Published';
  approvedAt?: string | null;
  created: string;
}

export interface GenerateMarketingContentPayload {
  sellerId: number;
  listingId?: number;
  platform: 'instagram' | 'facebook_group' | 'facebook_page';
  contentType: 'reel_script' | 'carousel' | 'group_post' | 'heritage_story';
  topic?: string;
  tone?: string;
}

export const marketingApi = {
  getContents: async (sellerId: number): Promise<MarketingContentItem[]> => {
    return request<MarketingContentItem[]>(`/api/marketing/contents?sellerId=${sellerId}`);
  },

  generateContent: async (payload: GenerateMarketingContentPayload): Promise<MarketingContentItem> => {
    return request<MarketingContentItem>('/api/marketing/contents/generate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

  updateContent: async (
    id: number,
    updates: { headline?: string; caption?: string; hashtags?: string; callToAction?: string }
  ): Promise<MarketingContentItem> => {
    return request<MarketingContentItem>(`/api/marketing/contents/${id}`, {
      method: 'PUT',
      body: JSON.stringify(updates),
    });
  },

  approveContent: async (id: number): Promise<MarketingContentItem> => {
    return request<MarketingContentItem>(`/api/marketing/contents/${id}/approve`, {
      method: 'POST',
    });
  },

  rejectContent: async (id: number): Promise<MarketingContentItem> => {
    return request<MarketingContentItem>(`/api/marketing/contents/${id}/reject`, {
      method: 'POST',
    });
  },

  deleteContent: async (id: number): Promise<void> => {
    return request<void>(`/api/marketing/contents/${id}`, {
      method: 'DELETE',
    });
  },
};
