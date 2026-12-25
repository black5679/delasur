export type ReferenceOption = { code: string; name: string };
export type ProductSubtypeOption = ReferenceOption & { productTypeId: number };
export type MeasurementUnitOption = ReferenceOption & { id: number; symbol: string };
export type ReferenceData = { identityDocumentTypes: ReferenceOption[]; voucherTypes: ReferenceOption[];
  currencies: ReferenceOption[]; paymentTerms: ReferenceOption[]; complaintStatuses: ReferenceOption[];
  productCollections: ReferenceOption[]; productSubtypes: ProductSubtypeOption[];
  gemConfigurations: ReferenceOption[]; weightUnits: ReferenceOption[];
  materialShapes: ReferenceOption[]; materialPositions: ReferenceOption[];
  materialTypes: ReferenceOption[]; measurementUnits: MeasurementUnitOption[] };
