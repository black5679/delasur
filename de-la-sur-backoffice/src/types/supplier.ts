export type Supplier = {
  id: number; name: string; documentType: string; documentNumber: string; contactName: string | null;
  email: string | null; phone: string | null; address: string | null; notes: string | null; isActive: boolean;
};
export type SupplierInput = Omit<Supplier, "id">;
