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
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatMenuModule } from '@angular/material/menu';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatSortModule, Sort } from '@angular/material/sort';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { debounceTime, distinctUntilChanged } from 'rxjs';

import { ApiError } from '../../../../core/models/api-error.model';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../../shared/components/page-header/page-header.component';
import { CustomerQuery, CustomerSortBy, SortDirection } from '../../models/customer-query.model';
import { Customer } from '../../models/customer.model';
import { CustomersApiService } from '../../services/customers-api.service';
import {
  CustomerFormDialogComponent,
  CustomerFormDialogData,
} from '../customer-form-dialog/customer-form-dialog.component';

@Component({
  selector: 'app-customers-list',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    EmptyStateComponent,
    PageHeaderComponent,
    MatButtonModule,
    MatChipsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatMenuModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatSlideToggleModule,
    MatSortModule,
    MatTableModule,
    MatTooltipModule,
  ],
  templateUrl: './customers-list.component.html',
  styleUrl: './customers-list.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CustomersListComponent implements OnInit {
  private readonly api = inject(CustomersApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialog = inject(MatDialog);
  private readonly snackbar = inject(MatSnackBar);

  readonly customers = signal<Customer[]>([]);
  readonly totalItems = signal(0);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  readonly page = signal(1);
  readonly pageSize = signal(10);
  readonly sortBy = signal<CustomerSortBy>('createdAt');
  readonly sortDir = signal<SortDirection>('desc');
  readonly includeInactive = signal(false);

  readonly searchControl = new FormControl<string>('', { nonNullable: true });
  readonly displayedColumns = [
    'fullName',
    'email',
    'phone',
    'documentNumber',
    'isActive',
    'actions',
  ];

  ngOnInit(): void {
    this.searchControl.valueChanges
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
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
        this.customers.set(result.items);
        this.totalItems.set(result.totalItems);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('No se pudieron cargar los clientes.');
        this.loading.set(false);
      },
    });
  }

  openCreateDialog(): void {
    const ref = this.dialog.open<CustomerFormDialogComponent, CustomerFormDialogData, Customer>(
      CustomerFormDialogComponent,
      {
        width: '640px',
        maxWidth: 'calc(100vw - 32px)',
        disableClose: true,
        data: { mode: 'create' },
      },
    );

    ref.afterClosed().subscribe((created) => {
      if (!created) {
        return;
      }

      this.snackbar.open('Cliente creado.', 'Cerrar', { duration: 3000 });
      this.load();
    });
  }

  openEditDialog(customer: Customer): void {
    const ref = this.dialog.open<CustomerFormDialogComponent, CustomerFormDialogData, Customer>(
      CustomerFormDialogComponent,
      {
        width: '640px',
        maxWidth: 'calc(100vw - 32px)',
        disableClose: true,
        data: { mode: 'edit', customer },
      },
    );

    ref.afterClosed().subscribe((updated) => {
      if (!updated) {
        return;
      }

      this.snackbar.open('Cliente actualizado.', 'Cerrar', { duration: 3000 });
      this.load();
    });
  }

  confirmDelete(customer: Customer): void {
    const ref = this.dialog.open<ConfirmDialogComponent, unknown, boolean>(ConfirmDialogComponent, {
      data: {
        title: 'Eliminar cliente',
        message: `Seguro que deseas eliminar a ${customer.fullName}? Esta accion no se puede deshacer.`,
        confirmText: 'Eliminar',
        confirmColor: 'warn',
      },
    });

    ref.afterClosed().subscribe((confirmed) => {
      if (!confirmed) {
        return;
      }

      this.api.delete(customer.id).subscribe({
        next: () => {
          this.snackbar.open('Cliente eliminado.', 'Cerrar', { duration: 3000 });
          this.load();
        },
        error: (error: ApiError) => {
          const message =
            error.status === 409
              ? 'No se puede eliminar: el cliente tiene pedidos asociados.'
              : 'Error al eliminar el cliente.';
          this.snackbar.open(message, 'Cerrar', { duration: 5000 });
        },
      });
    });
  }

  toggleActive(customer: Customer): void {
    this.api.toggleActive(customer, !customer.isActive).subscribe({
      next: () => {
        this.snackbar.open(
          customer.isActive ? 'Cliente desactivado.' : 'Cliente activado.',
          'Cerrar',
          { duration: 3000 },
        );
        this.load();
      },
      error: () => {
        this.snackbar.open('Error al actualizar el estado del cliente.', 'Cerrar', {
          duration: 5000,
        });
      },
    });
  }

  onPageChange(event: PageEvent): void {
    this.page.set(event.pageIndex + 1);
    this.pageSize.set(event.pageSize);
    this.load();
  }

  onSortChange(sort: Sort): void {
    if (!sort.active || !sort.direction) {
      this.sortBy.set('createdAt');
      this.sortDir.set('desc');
    } else {
      this.sortBy.set(sort.active as CustomerSortBy);
      this.sortDir.set(sort.direction as SortDirection);
    }

    this.page.set(1);
    this.load();
  }

  onToggleInactive(): void {
    this.includeInactive.update((value) => !value);
    this.page.set(1);
    this.load();
  }

  private getQuery(): CustomerQuery {
    return {
      page: this.page(),
      pageSize: this.pageSize(),
      search: this.searchControl.value || undefined,
      includeInactive: this.includeInactive(),
      sortBy: this.sortBy(),
      sortDir: this.sortDir(),
    };
  }
}
