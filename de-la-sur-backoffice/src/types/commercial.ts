export type InvoiceType = "Invoice" | "Receipt";
export type InvoiceStatus = "Pending" | "Processing" | "Accepted" | "Rejected";

export type PricingItem = {
  itemStockId: number;
  name: string;
  vaultName: string;
  stock: number;
  amount: number | null;
  currency: string | null;
};

export type Sale = {
  id: number;
  saleDate: string;
  customerDocumentNumber: string;
  customerName: string;
  total: number;
  paymentReference: string | null;
  itemCount: number;
  invoiceId: number | null;
  invoiceStatusId: number | null;
  invoiceStatusName: string | null;
  invoiceStatus: InvoiceStatus | string | number | null;
};

export type SaleInput = {
  invoiceType: InvoiceType;
  series: string;
  number: number;
  customerDocumentNumber: string;
  customerName: string;
  paymentReference: string | null;
  items: { itemStockId: number; quantity: number; unitPrice: number | null }[];
};

export type ElectronicInvoice = {
  id: number;
  saleId: number | null;
  type: InvoiceType;
  series: string;
  number: number;
  customerDocumentNumber: string;
  customerName: string;
  total: number;
  status: InvoiceStatus;
  message: string;
  documentReference: string | null;
  createdAt: string;
};

export type ElectronicInvoiceInput = {
  type: InvoiceType;
  series: string;
  number: number;
  customerDocumentNumber: string;
  customerName: string;
  total: number;
  taxTotal: number;
};
