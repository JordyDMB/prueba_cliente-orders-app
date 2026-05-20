import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { API_BASE_URL } from '../../../core/api/api-config';
import { PagedResult } from '../../customers/models/customer-query.model';
import { CreateOrderRequest, Order, UpdateOrderRequest } from '../models/order.model';
import { OrderQuery } from '../models/order-query.model';

@Injectable({ providedIn: 'root' })
export class OrdersApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = inject(API_BASE_URL);
  private readonly baseUrl = `${this.apiUrl}/orders`;

  getAll(query: OrderQuery): Observable<PagedResult<Order>> {
    let params = new HttpParams();

    if (query.status !== undefined) {
      params = params.set('status', String(query.status));
    }

    if (query.customerId) {
      params = params.set('customerId', query.customerId);
    }

    if (query.fromDate) {
      params = params.set('dateFrom', query.fromDate);
    }

    if (query.toDate) {
      params = params.set('dateTo', query.toDate);
    }

    return this.http
      .get<Order[]>(this.baseUrl, { params })
      .pipe(map((orders) => this.toPagedResult(orders, query)));
  }

  getById(id: string): Observable<Order> {
    return this.http.get<Order>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateOrderRequest): Observable<Order> {
    return this.http.post<Order>(this.baseUrl, request);
  }

  update(id: string, request: UpdateOrderRequest): Observable<Order> {
    return this.http.put<Order>(`${this.baseUrl}/${id}`, request);
  }

  complete(id: string): Observable<Order> {
    return this.http.post<Order>(`${this.baseUrl}/${id}/complete`, {});
  }

  cancel(id: string): Observable<Order> {
    return this.http.post<Order>(`${this.baseUrl}/${id}/cancel`, {});
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  private toPagedResult(orders: Order[], query: OrderQuery): PagedResult<Order> {
    const filtered = this.filterOrders(orders, query);
    const sorted = this.sortOrders(filtered, query);
    const start = (query.page - 1) * query.pageSize;
    const items = sorted.slice(start, start + query.pageSize);

    return {
      items,
      totalItems: sorted.length,
      page: query.page,
      pageSize: query.pageSize,
      totalPages: Math.ceil(sorted.length / query.pageSize),
    };
  }

  private filterOrders(orders: Order[], query: OrderQuery): Order[] {
    const search = query.search?.trim().toLowerCase();

    if (!search) {
      return orders;
    }

    return orders.filter((order) =>
      [order.orderNumber, order.customerFullName, order.statusName]
        .join(' ')
        .toLowerCase()
        .includes(search),
    );
  }

  private sortOrders(orders: Order[], query: OrderQuery): Order[] {
    const sortBy = query.sortBy ?? 'orderDate';
    const sortDir = query.sortDir ?? 'desc';

    return [...orders].sort((left, right) => {
      const leftValue = this.getSortValue(left, sortBy);
      const rightValue = this.getSortValue(right, sortBy);
      const result = leftValue.localeCompare(rightValue, undefined, {
        numeric: true,
        sensitivity: 'base',
      });

      return sortDir === 'asc' ? result : -result;
    });
  }

  private getSortValue(order: Order, sortBy: NonNullable<OrderQuery['sortBy']>): string {
    return String(order[sortBy] ?? '');
  }
}
