import { CommonModule } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatMenuModule } from '@angular/material/menu';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatSortModule, Sort } from '@angular/material/sort';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';
import { Observable, debounceTime } from 'rxjs';

import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../../shared/components/page-header/page-header.component';
import { Customer } from '../../../customers/models/customer.model';
import { Order, OrderStatus } from '../../models/order.model';
import { OrderQuery, OrderSortBy, SortDirection } from '../../models/order-query.model';
import { OrdersApiService } from '../../services/orders-api.service';
import { CustomerAutocompleteComponent } from '../../shared/customer-autocomplete/customer-autocomplete.component';
import { OrderStatusChipComponent } from '../../shared/order-status-chip/order-status-chip.component';

@Component({
  selector: 'app-orders-list',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    CustomerAutocompleteComponent,
    EmptyStateComponent,
    OrderStatusChipComponent,
    PageHeaderComponent,
    MatButtonModule,
    MatCardModule,
    MatDatepickerModule,
    MatDialogModule,
    MatDividerModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatMenuModule,
    MatNativeDateModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    MatSortModule,
    MatTableModule,
    MatTooltipModule,
  ],
  templateUrl: './orders-list.component.html',
  styleUrl: './orders-list.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OrdersListComponent implements OnInit {
  private readonly api = inject(OrdersApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialog = inject(MatDialog);
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly snackbar = inject(MatSnackBar);

  readonly orders = signal<Order[]>([]);
  readonly totalItems = signal(0);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  readonly page = signal(1);
  readonly pageSize = signal(10);
  readonly sortBy = signal<OrderSortBy>('orderDate');
  readonly sortDir = signal<SortDirection>('desc');

  readonly filtersForm = this.fb.group({
    search: this.fb.nonNullable.control(''),
    status: this.fb.control<OrderStatus | null>(null),
    customerId: this.fb.control<string | null>(null),
    fromDate: this.fb.control<Date | null>(null),
    toDate: this.fb.control<Date | null>(null),
  });

  readonly displayedColumns = [
    'orderNumber',
    'customer',
    'orderDate',
    'status',
    'totalAmount',
    'actions',
  ];

  readonly OrderStatus = OrderStatus;

  ngOnInit(): void {
    this.filtersForm.valueChanges
      .pipe(debounceTime(400), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.page.set(1);
        this.load();
      });

    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.api.getAll(this.getQuery()).subscribe({
      next: (result) => {
        this.orders.set(result.items);
        this.totalItems.set(result.totalItems);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('No se pudieron cargar los pedidos.');
        this.loading.set(false);
      },
    });
  }

  goToCreate(): void {
    void this.router.navigate(['/orders/new']);
  }

  goToDetail(order: Order): void {
    void this.router.navigate(['/orders', order.id]);
  }

  goToEdit(order: Order): void {
    if (order.status !== OrderStatus.Pending) {
      return;
    }

    void this.router.navigate(['/orders', order.id, 'edit']);
  }

  complete(order: Order): void {
    this.confirm(
      'Completar pedido',
      `Marcar el pedido ${order.orderNumber} como completado?`,
    ).subscribe((confirmed) => {
      if (!confirmed) {
        return;
      }

      this.api.complete(order.id).subscribe(() => {
        this.snackbar.open('Pedido completado.', 'Cerrar', { duration: 3000 });
        this.load();
      });
    });
  }

  cancel(order: Order): void {
    this.confirm('Cancelar pedido', `Cancelar el pedido ${order.orderNumber}?`, 'warn').subscribe(
      (confirmed) => {
        if (!confirmed) {
          return;
        }

        this.api.cancel(order.id).subscribe(() => {
          this.snackbar.open('Pedido cancelado.', 'Cerrar', { duration: 3000 });
          this.load();
        });
      },
    );
  }

  deleteOrder(order: Order): void {
    this.confirm(
      'Eliminar pedido',
      'Esta accion no se puede deshacer. Continuar?',
      'warn',
    ).subscribe((confirmed) => {
      if (!confirmed) {
        return;
      }

      this.api.delete(order.id).subscribe(() => {
        this.snackbar.open('Pedido eliminado.', 'Cerrar', { duration: 3000 });
        this.load();
      });
    });
  }

  clearFilters(): void {
    this.filtersForm.reset({
      search: '',
      status: null,
      customerId: null,
      fromDate: null,
      toDate: null,
    });
  }

  onCustomerFilterSelected(customer: Customer | null): void {
    this.filtersForm.controls.customerId.setValue(customer?.id ?? null);
  }

  onPageChange(event: PageEvent): void {
    this.page.set(event.pageIndex + 1);
    this.pageSize.set(event.pageSize);
    this.load();
  }

  onSortChange(sort: Sort): void {
    if (!sort.active || !sort.direction) {
      this.sortBy.set('orderDate');
      this.sortDir.set('desc');
    } else {
      this.sortBy.set(sort.active as OrderSortBy);
      this.sortDir.set(sort.direction as SortDirection);
    }

    this.page.set(1);
    this.load();
  }

  private getQuery(): OrderQuery {
    const filters = this.filtersForm.getRawValue();

    return {
      page: this.page(),
      pageSize: this.pageSize(),
      search: filters.search || undefined,
      status: filters.status ?? undefined,
      customerId: filters.customerId ?? undefined,
      fromDate: filters.fromDate ? this.toIsoDate(filters.fromDate) : undefined,
      toDate: filters.toDate ? this.toIsoDate(filters.toDate) : undefined,
      sortBy: this.sortBy(),
      sortDir: this.sortDir(),
    };
  }

  private confirm(
    title: string,
    message: string,
    confirmColor: 'primary' | 'warn' = 'primary',
  ): Observable<boolean | undefined> {
    const ref = this.dialog.open<ConfirmDialogComponent, unknown, boolean>(ConfirmDialogComponent, {
      data: { title, message, confirmText: 'Confirmar', confirmColor },
    });

    return ref.afterClosed();
  }

  private toIsoDate(date: Date): string {
    return date.toISOString().split('T')[0];
  }
}
