import apiClient from "../lib/apiClient";

export interface GoogleCalendarState {
  configured: boolean;
  connected: boolean;
  needsReconnect: boolean;
  pendingCount: number;
  lastSyncedAt?: string | null;
  error?: string | null;
  timeZone: string;
  petColorId: number;
  pasanacoColorId: number;
  tripColorId?: number;
  debtColorId?: number;
}

export type GoogleCalendarReturnPath = "/pet-care" | "/pasanaco" | "/reminders" | "/settings";

const endpoint = "/calendar/google";

export const GoogleCalendarService = {
  state: async (signal?: AbortSignal) =>
    (await apiClient.get<GoogleCalendarState>(endpoint, { signal })).data,
  connect: async (returnPath: GoogleCalendarReturnPath) =>
    (await apiClient.post<{ authorizationUrl: string }>(`${endpoint}/connect`, { returnPath })).data,
  retry: async () => (await apiClient.post<GoogleCalendarState>(`${endpoint}/retry`)).data,
  disconnect: async () => (await apiClient.delete<GoogleCalendarState>(endpoint)).data,
  updateColors: async (petColorId: number, pasanacoColorId: number, tripColorId?: number, debtColorId?: number) =>
    (await apiClient.put<GoogleCalendarState>(`${endpoint}/colors`, { petColorId, pasanacoColorId, tripColorId, debtColorId })).data,
};
