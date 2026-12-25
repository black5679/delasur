export type MasterDataItem = {
  id: number
  code: string
  name: string
  sortOrder: number
  isActive: boolean
  parentId?: number | null
  symbol?: string | null
  isFinal?: boolean | null
}

export type MasterDataInput = Omit<MasterDataItem, 'id'>
