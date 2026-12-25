export type CatalogType = "product" | "gem";

export type CatalogItem = {
  itemStockId: number;
  itemId: number;
  name: string;
  description: string | null;
  availableQuantity: number;
  vaultId: number;
  vaultName: string;
  length: number;
  width: number;
  height: number;
  carat: number;
  price: number | null;
  currency: string | null;
  catalogType: CatalogType;
  imagePath: string | null;
};

export type CartLine = CatalogItem & { quantity: number };
export type Category = "Todos" | "Anillos" | "Aretes" | "Collares" | "Pulseras" | "Otros";
export type StoreSession = { token: string; email: string; name: string };
export type AuthMode = "login" | "register" | "forgot-password" | "reset-password";
export type AuthForm = { firstName: string; lastName: string; email: string; password: string };
export type CheckoutForm = { invoiceType: 1 | 2; customerDocumentNumber: string; phoneNumber: string; street: string; city: string; state: string; postalCode: string };
export type CheckoutResult = { id: number; total: number; paymentCollected?: boolean };
export type RegisteredSale = { status: "registered"; id: number; total: number };
export type PaymentStatus = { status: string; id?: number; total?: number };
export type IzipaySession = { authorization: string; publicKey: string; sdkUrl: string; config: Record<string, unknown> };
