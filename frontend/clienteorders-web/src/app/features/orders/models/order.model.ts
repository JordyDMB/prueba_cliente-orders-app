import { OrderItem } from './order-item.model';

export enum OrderStatus {
  Pending = 0,
  Completed = 1,
  Cancelled = 2,
}

export interface Order {
  id: string;
  orderNumber: string;
  customerId: string;
  customerFullName: string;
  status: OrderStatus;
  statusName: string;
  orderDate: string;
  totalAmount: number;
  notes: string | null;
  completedAt: string | null;
  cancelledAt: string | null;
  createdAt: string;
  updatedAt: string;
  items: OrderItem[];
}

export interface CreateOrderRequest {
  customerId: string;
  orderDate: string;
  notes: string | null;
  items: CreateOrderItem[];
}

export interface CreateOrderItem {
  productName: string;
  quantity: number;
  unitPrice: number;
}

export type UpdateOrderRequest = CreateOrderRequest;
