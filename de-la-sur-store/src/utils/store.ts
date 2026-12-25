import type { CartLine, CatalogItem, Category, StoreSession } from "../types/store";

export const API_URL = import.meta.env.VITE_API_URL ?? "http://localhost:5000";
export const categories: Category[] = ["Todos", "Anillos", "Aretes", "Collares", "Pulseras", "Otros"];

export const categoryOf = (name: string): Category => {
  const normalized = name.toLowerCase();
  if (normalized.includes("anillo")) return "Anillos";
  if (normalized.includes("arete") || normalized.includes("pendiente")) return "Aretes";
  if (normalized.includes("collar") || normalized.includes("cadena") || normalized.includes("dije")) return "Collares";
  if (normalized.includes("pulsera") || normalized.includes("brazalete")) return "Pulseras";
  return "Otros";
};

export const money = (value: number | null, currency = "PEN") => value == null
  ? "Precio a consultar"
  : new Intl.NumberFormat("es-PE", { style: "currency", currency }).format(value);

export const productImageSrc = (item: Pick<CatalogItem, "imagePath">) =>
  item.imagePath ? `${API_URL}${item.imagePath}` : "/hero-jewelry.png";

export const productIdFromPath = () => {
  const match = window.location.pathname.match(/^\/producto\/(\d+)$/);
  return match ? Number(match[1]) : null;
};

export const readSession = (): StoreSession | null => {
  try { return JSON.parse(localStorage.getItem("dls-store-session") ?? "null") as StoreSession | null; }
  catch { return null; }
};

export const readCart = (): CartLine[] => {
  try { return JSON.parse(localStorage.getItem("dls-cart") ?? "[]") as CartLine[]; }
  catch { return []; }
};

export const loadCatalog = (path: string, type: CatalogItem["catalogType"]) => fetch(`${API_URL}${path}`)
  .then(response => {
    if (!response.ok) throw new Error("Catalog request failed");
    return response.json() as Promise<Omit<CatalogItem, "catalogType">[]>;
  })
  .then(data => data.map(item => ({ ...item, catalogType: type })));

export const loadPaymentScript = (source: string) => new Promise<void>((resolve, reject) => {
  const existing = document.querySelector<HTMLScriptElement>(`script[src="${source}"]`);
  if (existing) { resolve(); return; }
  const script = document.createElement("script");
  script.src = source;
  script.onload = () => resolve();
  script.onerror = () => reject(new Error("No se pudo cargar el formulario seguro de Izipay."));
  document.head.appendChild(script);
});
