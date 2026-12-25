export type PagedResponse<T> = {
  items: T[];
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
};

export type PageQuery = {
  page: number;
  pageSize: number;
  search?: string;
  status?: string;
  date?: string;
  dateFrom?: string;
  dateTo?: string;
  type?: string;
  statusId?: number;
};
