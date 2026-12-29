import { useCallback, useEffect, useMemo, useState } from "react";
import { apiClient, createMuayeneHub } from "./api/client";
import type { AuthResponse, MuayeneKaydi, PagedResult } from "./types";

export default function App() {
    const [token, setToken] = useState(() => localStorage.getItem("vt_token") ?? "");
    const [authMode, setAuthMode] = useState<"login" | "register">("login");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [authError, setAuthError] = useState<string | null>(null);

    const [pageNumber, setPageNumber] = useState(1);
    const pageSize = 5;
    const [paged, setPaged] = useState<PagedResult<MuayeneKaydi>>({
        items: [],
        pageNumber: 1,
        pageSize,
        totalCount: 0,
    });

    const [seciliId, setSeciliId] = useState<number | null>(null);
    const [detay, setDetay] = useState<MuayeneKaydi | null>(null);
    const [notlar, setNotlar] = useState<Array<{ id: number; metin?: string; icerik?: string; olusturulmaTarihi?: string }>>([]);

    const [yeniHayvanAdi, setYeniHayvanAdi] = useState("");
    const [yeniTur, setYeniTur] = useState("Kedi");
    const [yeniDurum, setYeniDurum] = useState("Beklemede");
    const [yeniNot, setYeniNot] = useState("");
    const [statusMsg, setStatusMsg] = useState<string | null>(null);

    const totalPages = useMemo(
        () => paged.totalPages ?? Math.max(1, Math.ceil(paged.totalCount / pageSize)),
        [paged.totalCount, paged.totalPages]
    );

    const yukleListe = useCallback(async (page = pageNumber) => {
        const res = await apiClient.get<PagedResult<MuayeneKaydi> | MuayeneKaydi[]>(
            "/api/muayenekayitlari",
            { params: { pageNumber: page, pageSize } }
        );

        if (Array.isArray(res.data)) {
            setPaged({ items: res.data, pageNumber: page, pageSize, totalCount: res.data.length });
            if (res.data.length > 0 && seciliId === null) setSeciliId(res.data[0].id);
            return;
        }

        setPaged(res.data);
        if (res.data.items.length > 0 && seciliId === null) {
            setSeciliId(res.data.items[0].id);
        }
    }, [pageNumber, seciliId]);

    const yukleDetay = useCallback(async (id: number) => {
        const res = await apiClient.get<MuayeneKaydi>(`/api/muayenekayitlari/${id}`);
        setDetay(res.data);
        try {
            const notRes = await apiClient.get("/api/musahedenotlari", {
                params: { muayeneKaydiId: id },
            });
            const liste = Array.isArray(notRes.data)
                ? notRes.data
                : (notRes.data?.items ?? notRes.data?.notlar ?? []);
            setNotlar(liste);
        } catch {
            setNotlar(res.data.notlar ?? []);
        }
    }, []);

    const handleAuth = async (e: React.FormEvent) => {
        e.preventDefault();
        setAuthError(null);
        try {
            const endpoint = authMode === "login" ? "/api/auth/login" : "/api/auth/register";
            const res = await apiClient.post<AuthResponse>(endpoint, { email, password });
            const jwt = res.data.token ?? res.data.accessToken ?? "";
            if (!jwt) {
                setAuthError("Yanıtta token bulunamadı.");
                return;
            }
            localStorage.setItem("vt_token", jwt);
            setToken(jwt);
            setStatusMsg(authMode === "login" ? "Giriş başarılı." : "Kayıt ve giriş başarılı.");
        } catch {
            setAuthError("Kimlik doğrulama başarısız.");
        }
    };

    const handleCikis = () => {
        localStorage.removeItem("vt_token");
        setToken("");
        setDetay(null);
    };

    const handleYeniKayit = async (e: React.FormEvent) => {
        e.preventDefault();
        const temizAd = yeniHayvanAdi.trim();
        if (!temizAd) return;
        setStatusMsg(null);
        try {
            const res = await apiClient.post<MuayeneKaydi>("/api/muayenekayitlari", {
                hayvanAdi: temizAd,
                tur: yeniTur,
                durum: yeniDurum,
            });
            setYeniHayvanAdi("");
            setPageNumber(1);
            if (res.data?.id) setSeciliId(res.data.id);
            await yukleListe(1);
            setStatusMsg("Yeni muayene kaydı oluşturuldu.");
        } catch {
            setStatusMsg("Kayıt oluşturulamadı. Alanları kontrol et.");
        }
    };

    const handleNotEkle = async (e: React.FormEvent) => {
        e.preventDefault();
        if (!seciliId || !yeniNot.trim()) return;
        setStatusMsg(null);
        try {
            await apiClient.post("/api/musahedenotlari", {
                muayeneKaydiId: seciliId,
                metin: yeniNot.trim(),
            });
            setYeniNot("");
            await yukleDetay(seciliId);
            setStatusMsg("Not eklendi.");
        } catch {
            setStatusMsg("Not eklenemedi.");
        }
    };

    useEffect(() => {
        if (!token) return;
        void yukleListe(pageNumber);
    }, [token, pageNumber, yukleListe]);

    useEffect(() => {
        if (!token || !seciliId) return;
        void yukleDetay(seciliId);

        const hub = createMuayeneHub(token);
        const grup = `muayene-${seciliId}`;

        hub.on("MuayeneGuncellendi", (guncel: MuayeneKaydi) => {
            if (guncel.id === seciliId) setDetay((prev) => (prev ? { ...prev, ...guncel } : guncel));
            void yukleListe(pageNumber);
        });

        hub.on("DurumGuncellendi", (payload: { id: number; durum: string }) => {
            if (payload.id === seciliId) {
                setDetay((prev) => (prev ? { ...prev, durum: payload.durum } : prev));
            }
            void yukleListe(pageNumber);
        });

        hub.on("NotEklendi", () => {
            void yukleDetay(seciliId);
        });

        hub
            .start()
            .then(() => hub.invoke("JoinGroup", grup))
            .catch(() => { });

        return () => {
            void hub.invoke("LeaveGroup", grup).catch(() => { });
            void hub.stop();
        };
    }, [token, seciliId, pageNumber, yukleDetay, yukleListe]);

    if (!token) {
        return (
            <main style={{ maxWidth: 420, margin: "48px auto", fontFamily: "sans-serif" }}>
                <h1>VeterinerTakip — {authMode === "login" ? "Giriş" : "Kayıt"}</h1>
                <div style={{ display: "flex", gap: 8, marginBottom: 12 }}>
                    <button type="button" onClick={() => setAuthMode("login")}>Giriş Yap</button>
                    <button type="button" onClick={() => setAuthMode("register")}>Kayıt Ol</button>
                </div>
                <form onSubmit={handleAuth} style={{ display: "grid", gap: 8 }}>
                    <input
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        placeholder="E-posta"
                        required
                    />
                    <input
                        type="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        placeholder="Şifre"
                        required
                    />
                    <button type="submit">{authMode === "login" ? "Giriş" : "Kaydol"}</button>
                </form>
                {authError && <p style={{ color: "crimson" }}>{authError}</p>}
            </main>
        );
    }

    return (
        <main style={{ padding: 24, fontFamily: "sans-serif", maxWidth: 1040, margin: "0 auto" }}>
            <header style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
                <h1>VeterinerTakip</h1>
                <button type="button" onClick={handleCikis}>Çıkış</button>
            </header>
            {statusMsg && <p>{statusMsg}</p>}

            <form onSubmit={handleYeniKayit} style={{ display: "flex", gap: 8, marginBottom: 20 }}>
                <input
                    value={yeniHayvanAdi}
                    onChange={(e) => setYeniHayvanAdi(e.target.value)}
                    placeholder="Hayvan adı (örn. Pamuk)"
                    required
                />
                <select value={yeniTur} onChange={(e) => setYeniTur(e.target.value)}>
                    <option value="Kedi">Kedi</option>
                    <option value="Kopek">Kopek</option>
                    <option value="Kus">Kus</option>
                    <option value="Diger">Diger</option>
                </select>
                <select value={yeniDurum} onChange={(e) => setYeniDurum(e.target.value)}>
                    <option value="Beklemede">Beklemede</option>
                    <option value="Tedavide">Tedavide</option>
                    <option value="Kapandi">Kapandi</option>
                </select>
                <button type="submit">Kayıt Oluştur</button>
            </form>

            <div style={{ display: "grid", gridTemplateColumns: "320px 1fr", gap: 24 }}>
                <section>
                    <h2>Muayene Kayıtları</h2>
                    <ul>
                        {paged.items.map((k) => (
                            <li key={k.id} style={{ marginBottom: 6 }}>
                                <button type="button" onClick={() => setSeciliId(k.id)}>
                                    #{k.id} {k.hayvanAdi ?? k.hastaAdi} ({k.durum})
                                </button>
                            </li>
                        ))}
                    </ul>
                    <div style={{ display: "flex", gap: 8, alignItems: "center" }}>
                        <button
                            type="button"
                            disabled={pageNumber <= 1}
                            onClick={() => setPageNumber((p) => Math.max(1, p - 1))}
                        >
                            Önceki
                        </button>
                        <span>Sayfa {pageNumber} / {totalPages}</span>
                        <button
                            type="button"
                            disabled={pageNumber >= totalPages}
                            onClick={() => setPageNumber((p) => Math.min(totalPages, p + 1))}
                        >
                            Sonraki
                        </button>
                    </div>
                </section>

                <section>
                    <h2>Kayıt Detayı & Canlı Not Akışı</h2>
                    {detay ? (
                        <>
                            <p>
                                <strong>#{detay.id}</strong> — {detay.hayvanAdi ?? detay.hastaAdi} | Durum: <strong>{detay.durum}</strong>
                            </p>
                            <ul>
                                {notlar.map((n) => (
                                    <li key={n.id}>
                                        [{n.olusturulmaTarihi ? new Date(n.olusturulmaTarihi).toLocaleString("tr-TR") : ""}] {n.metin ?? n.icerik}
                                    </li>
                                ))}
                            </ul>
                            <form onSubmit={handleNotEkle} style={{ display: "flex", gap: 8 }}>
                                <input
                                    value={yeniNot}
                                    onChange={(e) => setYeniNot(e.target.value)}
                                    placeholder="Yeni müşahede notu..."
                                />
                                <button type="submit">Not Ekle</button>
                            </form>
                        </>
                    ) : (
                        <p>Bir kayıt seçin.</p>
                    )}
                </section>
            </div>
        </main>
    );
}