import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE_URL } from '../../../core/api/api-config';
import { DashboardQuery, DashboardStatistics } from '../models/dashboard-statistics.model';

@Injectable({ providedIn: 'root' })
export class DashboardApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = inject(API_BASE_URL);
  private readonly baseUrl = `${this.apiUrl}/dashboard`;

  getStatistics(query: DashboardQuery): Observable<DashboardStatistics> {
    let params = new HttpParams();

    if (query.dateFrom) {
      params = params.set('dateFrom', query.dateFrom);
    }

    if (query.dateTo) {
      params = params.set('dateTo', query.dateTo);
    }

    return this.http.get<DashboardStatistics>(`${this.baseUrl}/statistics`, { params });
  }
}
