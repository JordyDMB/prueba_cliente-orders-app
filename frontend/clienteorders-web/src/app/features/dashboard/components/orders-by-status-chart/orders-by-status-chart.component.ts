import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { PieChartModule, ScaleType } from '@swimlane/ngx-charts';

import { OrdersByStatus } from '../../models/dashboard-statistics.model';

@Component({
  selector: 'app-orders-by-status-chart',
  standalone: true,
  imports: [MatCardModule, PieChartModule],
  templateUrl: './orders-by-status-chart.component.html',
  styleUrl: './orders-by-status-chart.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OrdersByStatusChartComponent {
  readonly data = input.required<OrdersByStatus>();

  readonly chartData = computed(() => {
    const data = this.data();
    return [
      { name: 'Pendientes', value: data.pending },
      { name: 'Completados', value: data.completed },
      { name: 'Cancelados', value: data.cancelled },
    ];
  });

  readonly hasData = computed(() => this.chartData().some((item) => item.value > 0));

  readonly colorScheme = {
    name: 'ordersByStatus',
    selectable: true,
    group: ScaleType.Ordinal,
    domain: ['#1976d2', '#43a047', '#e53935'],
  };
}
