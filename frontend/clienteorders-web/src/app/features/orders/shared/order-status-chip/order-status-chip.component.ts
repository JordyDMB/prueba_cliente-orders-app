import { NgClass } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { MatChipsModule } from '@angular/material/chips';

import { OrderStatus } from '../../models/order.model';

@Component({
  selector: 'app-order-status-chip',
  standalone: true,
  imports: [NgClass, MatChipsModule],
  templateUrl: './order-status-chip.component.html',
  styleUrl: './order-status-chip.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OrderStatusChipComponent {
  readonly status = input.required<OrderStatus>();

  readonly statusLabel = computed(() => {
    switch (this.status()) {
      case OrderStatus.Pending:
        return 'Pendiente';
      case OrderStatus.Completed:
        return 'Completado';
      case OrderStatus.Cancelled:
        return 'Cancelado';
    }
  });

  readonly statusClass = computed(() => ({
    'status-pending': this.status() === OrderStatus.Pending,
    'status-completed': this.status() === OrderStatus.Completed,
    'status-cancelled': this.status() === OrderStatus.Cancelled,
  }));
}
