export type CustomerSortBy = 'firstName' | 'lastName' | 'email' | 'documentNumber' | 'createdAt';
export type SortDirection = 'asc' | 'desc';

export interface CustomerQuery {
  page: number;
  pageSize: number;
  search?: string;
  includeInactive?: boolean;
  sortBy?: CustomerSortBy;
  sortDir?: SortDirection;
}

export interface PagedResult<T> {
  items: T[];
  totalItems: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
