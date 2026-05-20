import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';

import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { PageHeaderComponent } from '../../../../shared/components/page-header/page-header.component';
import { Order, OrderStatus } from '../../models/order.model';
import { OrdersApiService } from '../../services/orders-api.service';
import { OrderStatusChipComponent } from '../../shared/order-status-chip/order-status-chip.component';

@Component({
  selector: 'app-order-detail',
  standalone: true,
  imports: [
    CommonModule,
    OrderStatusChipComponent,
    PageHeaderComponent,
    MatButtonModule,
    MatCardModule,
    MatDialogModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTableModule,
  ],
  templateUrl: './order-detail.component.html',
  styleUrl: './order-detail.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OrderDetailComponent implements OnInit {
  private readonly api = inject(OrdersApiService);
  private readonly dialog = inject(MatDialog);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly snackbar = inject(MatSnackBar);

  readonly order = signal<Order | null>(null);
  readonly loading = signal(false);
  readonly OrderStatus = OrderStatus;
  readonly itemColumns = ['productName', 'quantity', 'unitPrice', 'subtotal'];

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      void this.router.navigate(['/orders']);
      return;
    }

    this.load(id);
  }

  load(id: string): void {
    this.loading.set(true);
    this.api.getById(id).subscribe({
      next: (order) => {
        this.order.set(order);
        this.loading.set(false);
      },
      error: () => {
        this.snackbar.open('No se pudo cargar el pedido.', 'Cerrar', { duration: 5000 });
        void this.router.navigate(['/orders']);
      },
    });
  }

  goBack(): void {
    void this.router.navigate(['/orders']);
  }

  goToEdit(): void {
    const order = this.order();
    if (!order || order.status !== OrderStatus.Pending) {
      return;
    }

    void this.router.navigate(['/orders', order.id, 'edit']);
  }

  complete(): void {
    const order = this.order();
    if (!order) {
      return;
    }

    this.confirm(
      'Completar pedido',
      `Marcar el pedido ${order.orderNumber} como completado?`,
    ).subscribe((confirmed) => {
      if (!confirmed) {
        return;
      }

      this.api.complete(order.id).subscribe(() => {
        this.snackbar.open('Pedido completado.', 'Cerrar', { duration: 3000 });
        this.load(order.id);
      });
    });
  }

  cancel(): void {
    const order = this.order();
    if (!order) {
      return;
    }

    this.confirm('Cancelar pedido', `Cancelar el pedido ${order.orderNumber}?`, 'warn').subscribe(
      (confirmed) => {
        if (!confirmed) {
          return;
        }

        this.api.cancel(order.id).subscribe(() => {
          this.snackbar.open('Pedido cancelado.', 'Cerrar', { duration: 3000 });
          this.load(order.id);
        });
      },
    );
  }

  deleteOrder(): void {
    const order = this.order();
    if (!order) {
      return;
    }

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
        void this.router.navigate(['/orders']);
      });
    });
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
}
