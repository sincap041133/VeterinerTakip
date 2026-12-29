export type MuayeneDurumu = "Beklemede" | "Muayenede" | "Taburcu" | "Kapandi" | string;

export interface MusahedeNotu {
  id: number;
  muayeneKaydiId: number;
  icerik: string;
  olusturulmaTarihi: string;
}

export interface MuayeneKaydi {
  id: number;
  hastaAdi: string;
  hayvanAdi?: string;
  tur?: string;
  durum: MuayeneDurumu;
  notlar?: MusahedeNotu[];
}

export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages?: number;
}

export interface AuthResponse {
  token?: string;
  accessToken?: string;
}
