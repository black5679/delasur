export type ProductType = { id: number; code: string; name: string; isActive: boolean };
export type SlotType = { id: number; code: string; name: string; materialType: "Gem" | "Metal"; isActive: boolean };
export type SlotTypeInput = { code: string; name: string; materialType: "Gem" | "Metal"; isActive: boolean };
