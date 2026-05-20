import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { API_BASE_URL } from '../../../core/api/api-config';
import { CustomerQuery, PagedResult } from '../models/customer-query.model';
import { CreateCustomerRequest, Customer, UpdateCustomerRequest } from '../models/customer.model';

@Injectable({ providedIn: 'root' })
export class CustomersApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = inject(API_BASE_URL);
  private readonly baseUrl = `${this.apiUrl}/customers`;

  getAll(query: CustomerQuery): Observable<PagedResult<Customer>> {
    const params = new HttpParams().set('includeInactive', String(query.includeInactive ?? false));

    return this.http
      .get<Customer[]>(this.baseUrl, { params })
      .pipe(map((customers) => this.toPagedResult(customers, query)));
  }

  getById(id: string): Observable<Customer> {
    return this.http.get<Customer>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateCustomerRequest): Observable<Customer> {
    return this.http.post<Customer>(this.baseUrl, request);
  }

  update(id: string, request: UpdateCustomerRequest): Observable<Customer> {
    return this.http.put<Customer>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  toggleActive(customer: Customer, isActive: boolean): Observable<Customer> {
    return this.update(customer.id, {
      firstName: customer.firstName,
      lastName: customer.lastName,
      email: customer.email,
      phone: customer.phone,
      documentNumber: customer.documentNumber,
      address: customer.address,
      isActive,
    });
  }

  private toPagedResult(customers: Customer[], query: CustomerQuery): PagedResult<Customer> {
    const filtered = this.filterCustomers(customers, query);
    const sorted = this.sortCustomers(filtered, query);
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

  private filterCustomers(customers: Customer[], query: CustomerQuery): Customer[] {
    const search = query.search?.trim().toLowerCase();
    const byActive = query.includeInactive
      ? customers
      : customers.filter((customer) => customer.isActive);

    if (!search) {
      return byActive;
    }

    return byActive.filter((customer) =>
      [customer.fullName, customer.email, customer.documentNumber]
        .join(' ')
        .toLowerCase()
        .includes(search),
    );
  }

  private sortCustomers(customers: Customer[], query: CustomerQuery): Customer[] {
    const sortBy = query.sortBy ?? 'createdAt';
    const sortDir = query.sortDir ?? 'desc';

    return [...customers].sort((left, right) => {
      const leftValue = this.getSortValue(left, sortBy);
      const rightValue = this.getSortValue(right, sortBy);
      const result = leftValue.localeCompare(rightValue, undefined, {
        numeric: true,
        sensitivity: 'base',
      });

      return sortDir === 'asc' ? result : -result;
    });
  }

  private getSortValue(customer: Customer, sortBy: NonNullable<CustomerQuery['sortBy']>): string {
    return customer[sortBy] ?? '';
  }
}
