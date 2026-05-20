import { PagedResult } from '../../customers/models/customer-query.model';
import { Order, OrderStatus } from './order.model';

export type OrderSortBy = 'orderDate' | 'orderNumber' | 'totalAmount' | 'status';
export type SortDirection = 'asc' | 'desc';

export interface OrderQuery {
  page: number;
  pageSize: number;
  search?: string;
  status?: OrderStatus;
  customerId?: string;
  fromDate?: string;
  toDate?: string;
  sortBy?: OrderSortBy;
  sortDir?: SortDirection;
}

export type OrderPagedResult = PagedResult<Order>;
