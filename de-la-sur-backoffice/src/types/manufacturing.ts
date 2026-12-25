export type ManufacturingMaterialInput = { itemStockId: number; quantity: number };
export type ManufacturingMaterial = ManufacturingMaterialInput & { itemId: number; name: string; vaultName: string; availableQuantity: number };
export type RawMaterialStock = { itemStockId: number; itemId: number; name: string; vaultName: string; availableQuantity: number; length: number; width: number; height: number; carat: number };
export type ManufacturingOrder = { id: number; productId: number; productName: string; destinationVaultId: number; destinationVaultName: string; quantity: number; status: "Pending" | "Confirmed" | "Cancelled"; notes: string | null; createdAt: string; confirmedAt: string | null; materials: ManufacturingMaterial[] };
export type ManufacturingInput = { productId: number; destinationVaultId: number; quantity: number; notes: string | null; materials: ManufacturingMaterialInput[] };
