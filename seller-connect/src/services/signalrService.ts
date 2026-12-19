import * as signalR from '@microsoft/signalr';
import Constants from 'expo-constants';
import { NativeModules, Platform } from 'react-native';
import {
  ChatMessage,
  ChatConversation,
  MobileInquiryNotification,
  LoginResponse
} from '../types';

function resolveDevHostUrl(): string {
  // 1. Extract current PC LAN IP dynamically from Expo Metro hostUri (e.g. "192.168.1.37:8081")
  const hostUri =
    Constants.expoConfig?.hostUri ||
    (Constants as any).manifest2?.extra?.expoGo?.debuggerHost ||
    (Constants as any).manifest?.debuggerHost;

  if (typeof hostUri === 'string' && hostUri.length > 0) {
    const host = hostUri.split(':')[0];
    if (host && host !== 'localhost' && host !== '127.0.0.1') {
      return `http://${host}:3000`;
    }
  }

  // 2. Fallback: extract host from React Native bundle scriptURL
  const scriptURL: string | undefined = NativeModules?.SourceCode?.scriptURL;
  if (typeof scriptURL === 'string' && scriptURL.startsWith('http')) {
    const match = scriptURL.match(/^https?:\/\/([^/:]+)/);
    if (match && match[1] && match[1] !== 'localhost' && match[1] !== '127.0.0.1') {
      return `http://${match[1]}:3000`;
    }
  }

  // 3. Final fallback
  return typeof __DEV__ !== 'undefined' && __DEV__
    ? 'http://192.168.1.37:3000'
    : 'https://thcwatches.com';
}

export class SignalRService {
  private hubConnection: signalR.HubConnection | null = null;
  private serverUrl: string;
  private accessToken: string | null = null;

  private getAuthHeaders(): Record<string, string> {
    return this.accessToken ? { Authorization: `Bearer ${this.accessToken}` } : {};
  }

  constructor(serverUrl?: string) {
    if (serverUrl) {
      this.serverUrl = serverUrl;
      return;
    }

    // Safely check for browser environment without throwing in React Native (Android/iOS)
    if (
      typeof window !== 'undefined' &&
      typeof window.location !== 'undefined' &&
      window.location &&
      window.location.origin
    ) {
      this.serverUrl = window.location.origin.includes('localhost')
        ? resolveDevHostUrl()
        : window.location.origin;
    } else {
      // In React Native mobile environment: resolve current dev machine LAN IP dynamically
      this.serverUrl = resolveDevHostUrl();
    }
  }

  public getServerUrl(): string {
    return this.serverUrl;
  }

  public setServerUrl(url: string): void {
    this.serverUrl = url;
  }

  // Authenticate seller user against backend UserManagement API
  public async login(usernameOrEmail: string, password: string): Promise<LoginResponse> {
    this.accessToken = null;
    const res = await fetch(`${this.serverUrl}/api/users/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        usernameOrEmail,
        password,
        isMobileApp: Platform.OS !== 'web'
      })
    });

    if (!res.ok) {
      const errData = await res.json().catch(() => ({}));
      throw new Error(errData.message || `Login failed with status ${res.status}`);
    }

    const response: LoginResponse = await res.json();
    this.accessToken = response.token;
    return response;
  }

  // Load conversations specifically for this logged-in seller
  public async fetchConversations(sellerId: number): Promise<ChatConversation[]> {
    try {
      const res = await fetch(`${this.serverUrl}/api/chat/conversations?sellerId=${sellerId}`, {
        headers: this.getAuthHeaders()
      });
      if (!res.ok) return [];
      return await res.json();
    } catch (e) {
      console.warn('fetchConversations error:', e);
      return [];
    }
  }

  // Load mobile push notifications specifically for this logged-in seller
  public async fetchNotifications(sellerId: number): Promise<MobileInquiryNotification[]> {
    try {
      const res = await fetch(`${this.serverUrl}/api/chat/notifications?sellerId=${sellerId}`, {
        headers: this.getAuthHeaders()
      });
      if (!res.ok) return [];
      return await res.json();
    } catch (e) {
      console.warn('fetchNotifications error:', e);
      return [];
    }
  }

  // Load messages for a given conversation
  public async fetchMessages(conversationId: string): Promise<ChatMessage[]> {
    try {
      const res = await fetch(`${this.serverUrl}/api/chat/messages?conversationId=${encodeURIComponent(conversationId)}`, {
        headers: this.getAuthHeaders()
      });
      if (!res.ok) return [];
      return await res.json();
    } catch (e) {
      console.warn('fetchMessages error:', e);
      return [];
    }
  }

  // Mark all buyer messages in a conversation as read on the backend
  public async markConversationRead(conversationId: string): Promise<void> {
    try {
      await fetch(
        `${this.serverUrl}/api/chat/conversations/${encodeURIComponent(conversationId)}/read?reader=seller`,
        { method: 'POST', headers: this.getAuthHeaders() }
      );
    } catch {}
  }

  // Delete one or more conversations and their chat history on the backend
  public async deleteConversations(conversationIds: string[]): Promise<void> {
    if (!conversationIds || conversationIds.length === 0) return;
    try {
      await fetch(`${this.serverUrl}/api/chat/conversations/delete`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', ...this.getAuthHeaders() },
        body: JSON.stringify(conversationIds)
      });
    } catch {}
  }

  public async startConnection(
    sellerId: number,
    onNewInquiry: (notification: MobileInquiryNotification) => void,
    onReceiveMessage: (message: ChatMessage) => void
  ): Promise<boolean> {
    try {
      if (!this.accessToken) return false;

      if (this.hubConnection) {
        try {
          await this.hubConnection.stop();
        } catch {}
      }

      const hubUrl = `${this.serverUrl}/hubs/chat`;
      this.hubConnection = new signalR.HubConnectionBuilder()
        .withUrl(hubUrl, {
          skipNegotiation: false,
          transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.LongPolling,
          accessTokenFactory: () => this.accessToken ?? ''
        })
        .withAutomaticReconnect([0, 2000, 5000, 10000])
        .build();

      this.hubConnection.on('NewInquiryAlert', (notif: MobileInquiryNotification) => {
        onNewInquiry(notif);
      });

      this.hubConnection.on('ReceiveMessage', (msg: ChatMessage) => {
        onReceiveMessage(msg);
      });

      await this.hubConnection.start();
      // Register this mobile connection exclusively to this seller's channel
      await this.hubConnection.invoke('RegisterSeller', Number(sellerId));
      return true;
    } catch (err) {
      console.warn('SignalR mobile connection note (local fallback active):', err);
      return false;
    }
  }

  public async joinConversation(conversationId: string): Promise<void> {
    if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
      try {
        await this.hubConnection.invoke('JoinConversation', conversationId);
      } catch (e) {
        console.warn('JoinConversation error:', e);
      }
    }
  }

  public async sendMessage(message: ChatMessage): Promise<void> {
    if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
      try {
        await this.hubConnection.invoke('SendMessage', message);
      } catch (e) {
        console.warn('SignalR sendMessage error:', e);
      }
    }

    // Also attempt REST fallback to ensure persistence
    try {
      await fetch(`${this.serverUrl}/api/chat/messages`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', ...this.getAuthHeaders() },
        body: JSON.stringify(message)
      });
    } catch {}
  }

  public stopConnection(): void {
    if (this.hubConnection) {
      this.hubConnection.stop().catch(() => {});
      this.hubConnection = null;
    }
  }

  public setAccessToken(token: string | null): void {
    this.accessToken = token;
  }

  public getAccessToken(): string | null {
    return this.accessToken;
  }

  public async registerPushToken(
    sellerId: number,
    expoPushToken: string,
    platform: string
  ): Promise<{ ok: boolean; status?: number; error?: string }> {
    try {
      const res = await fetch(`${this.serverUrl}/api/chat/push-tokens`, {
        method: 'POST',
        headers: {
          ...this.getAuthHeaders(),
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ sellerId, expoPushToken, platform }),
      });
      if (!res.ok) {
        const text = await res.text().catch(() => '');
        return { ok: false, status: res.status, error: text || `HTTP ${res.status}` };
      }
      return { ok: true, status: res.status };
    } catch (e: any) {
      console.warn('Error registering Expo push token:', e);
      return { ok: false, error: e?.message || 'Network error' };
    }
  }

  public async unregisterPushToken(sellerId: number, expoPushToken: string): Promise<void> {
    try {
      await fetch(
        `${this.serverUrl}/api/chat/push-tokens?sellerId=${sellerId}&expoPushToken=${encodeURIComponent(expoPushToken)}`,
        {
          method: 'DELETE',
          headers: this.getAuthHeaders(),
        }
      );
    } catch (e) {
      console.warn('Error unregistering Expo push token:', e);
    }
  }

  public clearAccessToken(): void {
    this.accessToken = null;
  }
}

export const signalRService = new SignalRService();
