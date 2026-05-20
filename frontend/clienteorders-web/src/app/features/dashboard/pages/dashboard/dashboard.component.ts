import { CommonModule, CurrencyPipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { debounceTime } from 'rxjs';

import { PageHeaderComponent } from '../../../../shared/components/page-header/page-header.component';
import { KpiCardComponent } from '../../components/kpi-card/kpi-card.component';
import { OrdersByDayChartComponent } from '../../components/orders-by-day-chart/orders-by-day-chart.component';
import { OrdersByStatusChartComponent } from '../../components/orders-by-status-chart/orders-by-status-chart.component';
import {
  DashboardQuery,
  DashboardStatistics,
  OrdersByStatus,
} from '../../models/dashboard-statistics.model';
import { DashboardApiService } from '../../services/dashboard-api.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    KpiCardComponent,
    OrdersByDayChartComponent,
    OrdersByStatusChartComponent,
    PageHeaderComponent,
    MatButtonModule,
    MatCardModule,
    MatDatepickerModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatNativeDateModule,
    MatProgressSpinnerModule,
    MatTooltipModule,
  ],
  providers: [CurrencyPipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardComponent implements OnInit {
  private readonly api = inject(DashboardApiService);
  private readonly currencyPipe = inject(CurrencyPipe);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);

  readonly stats = signal<DashboardStatistics | null>(null);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  readonly filtersForm = this.fb.nonNullable.group({
    fromDate: [this.defaultFromDate()],
    toDate: [new Date()],
  });

  readonly totalOrders = computed(() => this.stats()?.totalOrders ?? 0);
  readonly completedOrders = computed(() => this.stats()?.completedOrders ?? 0);
  readonly pendingOrders = computed(() => this.stats()?.pendingOrders ?? 0);
  readonly activeCustomers = computed(() => this.stats()?.activeCustomers ?? 0);
  readonly totalRevenue = computed(
    () =>
      this.currencyPipe.transform(this.stats()?.totalAmount ?? 0, 'USD', 'symbol', '1.2-2') ??
      '$0.00',
  );
  readonly completionRate = computed(() => {
    const stats = this.stats();
    if (!stats || stats.totalOrders === 0) {
      return '0.0%';
    }

    return `${((stats.completedOrders / stats.totalOrders) * 100).toFixed(1)}%`;
  });
  readonly ordersByStatus = computed<OrdersByStatus>(() => ({
    pending: this.stats()?.pendingOrders ?? 0,
    completed: this.stats()?.completedOrders ?? 0,
    cancelled: this.stats()?.cancelledOrders ?? 0,
  }));

  ngOnInit(): void {
    this.filtersForm.valueChanges
      .pipe(debounceTime(300), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.load());

    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.api.getStatistics(this.getQuery()).subscribe({
      next: (stats) => {
        this.stats.set(stats);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('No se pudieron cargar las estadisticas.');
        this.loading.set(false);
      },
    });
  }

  refresh(): void {
    this.load();
  }

  private getQuery(): DashboardQuery {
    const value = this.filtersForm.getRawValue();

    return {
      dateFrom: value.fromDate ? this.toIsoDate(value.fromDate) : undefined,
      dateTo: value.toDate ? this.toIsoDate(value.toDate) : undefined,
    };
  }

  private defaultFromDate(): Date {
    const date = new Date();
    date.setDate(date.getDate() - 30);
    return date;
  }

  private toIsoDate(date: Date): string {
    return date.toISOString().split('T')[0];
  }
}
