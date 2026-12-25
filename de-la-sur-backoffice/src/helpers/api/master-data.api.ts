import httpClient from '@/helpers/httpClient'
import type { MasterDataInput, MasterDataItem } from '@/types/master-data'

export const masterDataApi = {
  get: (catalog: string) => httpClient.get<MasterDataItem[]>(`/MasterData/${catalog}`),
  create: (catalog: string, input: MasterDataInput) => httpClient.post(`/MasterData/${catalog}`, input),
  update: (catalog: string, id: number, input: MasterDataInput) =>
    httpClient.put(`/MasterData/${catalog}/${id}`, input),
}
