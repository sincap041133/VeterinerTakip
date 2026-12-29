import axios from "axios";
import * as signalR from "@microsoft/signalr";

const API_BASE = import.meta.env.VITE_API_URL ?? "http://localhost:5000";

export const apiClient = axios.create({
  baseURL: API_BASE,
});

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem("vt_token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export function createMuayeneHub(token?: string) {
  return new signalR.HubConnectionBuilder()
    .withUrl(`${API_BASE}/hubs/muayene`, {
      accessTokenFactory: () => token ?? localStorage.getItem("vt_token") ?? "",
    })
    .withAutomaticReconnect()
    .build();
}
