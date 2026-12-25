export type Vault = {
  id: number;
  vaultTypeId: number;
  vaultTypeCode: string;
  vaultTypeName: string;
  name: string;
  isActive: boolean;
  availableQuantity: number;
  stockVariants: number;
};

export type VaultType = { id: number; code: string; name: string };
export type VaultInput = { vaultTypeId: number; name: string; isActive: boolean };
