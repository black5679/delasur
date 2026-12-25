export type WeightUnit = "Gram" | "Carat";
export type GemConfiguration = "None" | "Center" | "Sides" | "CenterAndSides" | "Custom";
export type ProductMaterial = {
  itemId: number; name: string; quantity: number; slotTypeId: number; slotTypeName: string;
  slotName: string; estimatedWeight: number; weightUnit: WeightUnit; wastePercentage: number;
  isRequired: boolean; position: string | null; shape: string | null;
  length: number | null; width: number | null;
};
export type RecipeMaterial = { itemId: number; name: string; type: "Gem" | "Metal" };
export type ProductImage = { id: number; fileName: string; isPrimary: boolean; sortOrder: number; path: string };
export type ProductMaterialInput = Omit<ProductMaterial, "name" | "slotTypeName">;
export type ManagedProduct = {
  id: number; itemId: number; productTypeId: number; productTypeName: string;
  name: string; sku: string; collection: string | null; subtype: string | null;
  gemConfiguration: GemConfiguration; description: string | null; isActive: boolean;
  availableQuantity: number; materials: ProductMaterial[]; images: ProductImage[];
};
export type ManagedProductInput = {
  name: string; sku: string; productTypeId: number; collection: string | null;
  subtype: string | null; gemConfiguration: GemConfiguration; description: string | null;
  isActive: boolean; materials: ProductMaterialInput[];
};
