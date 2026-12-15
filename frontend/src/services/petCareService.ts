import apiClient from "../lib/apiClient";
import { EntryStatus, type ConfirmLedgerEntryPayload } from "../types/ledger";

export interface PetExpense {
  id: string;
  date: string;
  description: string;
  conceptName: string;
  accountName: string;
  amount: number;
  allocatedAmount?: number;
  status?: EntryStatus;
}

export interface PetPass {
  id: string;
  purchasedOn: string;
  minutes: number;
  usedMinutes: number;
  remainingMinutes: number;
  plannedMinutes?: number;
  expense: PetExpense;
}

export interface PetUsage {
  id: string;
  date: string;
  minutes: number;
  startTime?: string | null;
  endTime?: string | null;
  note?: string | null;
  isPlanned?: boolean;
  allocations: { passId: string; purchasedOn: string; minutes: number }[];
}

export interface PetSummary {
  purchasedMinutes: number;
  usedMinutes: number;
  availableMinutes: number;
  totalSpent: number;
  passes: PetPass[];
  usages: PetUsage[];
  careStays: PetCareStay[];
  plannedMinutes?: number;
}

export type PetCareProvider = "daycare" | "sofia";
export type PetCareKind = "day" | "night" | "cancellation";

export interface PetCareStay {
  id: string;
  provider: PetCareProvider;
  kind: PetCareKind;
  date: string;
  startTime: string | null;
  endTime: string | null;
  nights: number;
  amount: number;
  note: string | null;
  expense: PetExpense | null;
}

export type SavePetCareStay = Omit<PetCareStay, "expense">;

export interface PayPetCare {
  stayIds: string[];
  ledgerEntryId?: string;
  newExpense?: BuyPetPass["newExpense"];
  newForecast?: BuyPetPass["newExpense"];
}

export function isCarePaid(stay: PetCareStay) {
  return !!stay.expense && (stay.expense.status ?? EntryStatus.Paid) === EntryStatus.Paid;
}

export function isCareForecast(stay: PetCareStay) {
  return stay.expense?.status === EntryStatus.Planned || stay.expense?.status === EntryStatus.Pending;
}

export function careStayDescription(stay: PetCareStay) {
  if (stay.kind === "cancellation") return "Cancelación sin previo aviso";
  if (stay.kind === "night") {
    const nights = `${stay.nights} ${stay.nights === 1 ? "noche" : "noches"}`;
    if (!stay.startTime) return nights;
    return `${nights} · entra ${stay.startTime.slice(0, 5)}${stay.endTime ? ` · recoge ${stay.endTime.slice(0, 5)}` : ""}`;
  }
  return `${stay.startTime?.slice(0, 5)}–${stay.endTime?.slice(0, 5)}`;
}

export const petDaycarePackages = [
  { id: "6-1", days: 1, dailyHours: 6, price: 13 },
  { id: "6-5", days: 5, dailyHours: 6, price: 55 },
  { id: "6-10", days: 10, dailyHours: 6, price: 100 },
  { id: "6-20", days: 20, dailyHours: 6, price: 160 },
  { id: "12-1", days: 1, dailyHours: 12, price: 21 },
  { id: "12-5", days: 5, dailyHours: 12, price: 95 },
  { id: "12-10", days: 10, dailyHours: 12, price: 180 },
  { id: "12-20", days: 20, dailyHours: 12, price: 320 },
];

export function daycareNightPrice(nights: number) {
  return nights >= 6 ? nights * 21 : [0, 28, 52, 75, 96, 115][nights];
}

export function careProviderName(provider: PetCareProvider) {
  return provider === "sofia" ? "Sofía · Niñera" : "Guardería";
}

export function timeRangeMinutes(startTime: string, endTime: string) {
  if (!startTime || !endTime) return 0;
  const [startHour, startMinute] = startTime.split(":").map(Number);
  const [endHour, endMinute] = endTime.split(":").map(Number);
  return (endHour - startHour) * 60 + endMinute - startMinute;
}

export interface BuyPetPass {
  id: string;
  minutes: number;
  ledgerEntryId?: string;
  newExpense?: { conceptId: string; accountId: string; date: string; amount: number };
  newForecast?: BuyPetPass["newExpense"];
}

export function isPassForecast(pass: PetPass) {
  return pass.expense.status === EntryStatus.Planned || pass.expense.status === EntryStatus.Pending;
}

export interface SavePetUsage {
  id: string;
  date: string;
  startTime: string;
  endTime: string;
  note: string;
}

export function duration(minutes: number) {
  const hours = Math.floor(minutes / 60);
  const remainder = minutes % 60;
  return [hours > 0 || remainder === 0 ? `${hours} h` : "", remainder > 0 ? `${remainder} min` : ""]
    .filter(Boolean).join(" ");
}

export const PetCareService = {
  get: async () => (await apiClient.get<PetSummary>("/pet-care")).data,
  expenses: async (month: string, provider?: PetCareProvider, forecasts = false) => (await apiClient.get<PetExpense[]>("/pet-care/expenses", {
    params: { year: Number(month.slice(0, 4)), month: Number(month.slice(5, 7)), provider, forecasts: forecasts || undefined },
  })).data,
  buy: async (payload: BuyPetPass) => (await apiClient.post<PetSummary>("/pet-care/passes", payload)).data,
  removePass: async (id: string) => (await apiClient.delete<PetSummary>(`/pet-care/passes/${id}`)).data,
  confirmPassPayment: async (id: string, payload: ConfirmLedgerEntryPayload) =>
    (await apiClient.post<PetSummary>(`/pet-care/passes/${id}/confirm`, payload)).data,
  saveUsage: async (payload: SavePetUsage, editing: boolean) => editing
    ? (await apiClient.put<PetSummary>(`/pet-care/usage/${payload.id}`, payload)).data
    : (await apiClient.post<PetSummary>("/pet-care/usage", payload)).data,
  removeUsage: async (id: string) => (await apiClient.delete<PetSummary>(`/pet-care/usage/${id}`)).data,
  saveCare: async (payload: SavePetCareStay, editing: boolean) => editing
    ? (await apiClient.put<PetSummary>(`/pet-care/care/${payload.id}`, payload)).data
    : (await apiClient.post<PetSummary>("/pet-care/care", payload)).data,
  removeCare: async (id: string) => (await apiClient.delete<PetSummary>(`/pet-care/care/${id}`)).data,
  payCare: async (payload: PayPetCare) => (await apiClient.post<PetSummary>("/pet-care/care/payments", payload)).data,
  unlinkCarePayment: async (id: string) => (await apiClient.delete<PetSummary>(`/pet-care/care/${id}/payment`)).data,
  confirmCarePayment: async (id: string, payload: ConfirmLedgerEntryPayload) =>
    (await apiClient.post<PetSummary>(`/pet-care/care/payments/${id}/confirm`, payload)).data,
};
