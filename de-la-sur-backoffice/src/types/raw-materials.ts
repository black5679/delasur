export type Gems = { id: number; itemId: number; name: string };
export type RawMaterialStock = { itemStockId: number; vaultId: number; vaultName: string; quantity: number; length: number; width: number; height: number; carat: number };
export type RawMaterial = {
  id: number; itemId: number; type: "Gem" | "Metal"; name: string;
  description: string | null; isActive: boolean; classification: string;
  color: string; quality: string; totalStock: number; stocks: RawMaterialStock[];
};
export type Lookup = { id: number; code: string; name: string };
export type ColorLookup = Lookup & { colorHex: string };
export type PurityLookup = Lookup & { metalSubcategoryId: number };
export type RawMaterialCatalogs = {
  clarities: Lookup[]; colors: ColorLookup[]; cuts: Lookup[];
  gemSubcategories: Lookup[]; metalSubcategories: Lookup[]; purities: PurityLookup[];
};
export type GemInput = { clarityId: number; colorId: number; cutId: number; gemSubcategoryId: number; name: string; description: string | null };
export type MetalInput = { colorId: number; purityId: number; metalSubcategoryId: number; name: string; description: string | null };