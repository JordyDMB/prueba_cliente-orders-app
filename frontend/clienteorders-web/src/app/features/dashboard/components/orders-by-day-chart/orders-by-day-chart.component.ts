import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { LineChartModule, ScaleType } from '@swimlane/ngx-charts';

import { DailyOrderActivity } from '../../models/dashboard-statistics.model';

@Component({
  selector: 'app-orders-by-day-chart',
  standalone: true,
  imports: [MatCardModule, LineChartModule],
  templateUrl: './orders-by-day-chart.component.html',
  styleUrl: './orders-by-day-chart.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OrdersByDayChartComponent {
  readonly data = input.required<DailyOrderActivity[]>();

  readonly chartData = computed(() => [
    {
      name: 'Pedidos',
      series: this.data().map((point) => ({
        name: this.formatDate(point.date),
        value: point.ordersCount,
      })),
    },
    {
      name: 'Monto',
      series: this.data().map((point) => ({
        name: this.formatDate(point.date),
        value: Number(point.totalAmount.toFixed(2)),
      })),
    },
  ]);

  readonly colorScheme = {
    name: 'ordersByDay',
    selectable: true,
    group: ScaleType.Ordinal,
    domain: ['#1976d2', '#43a047'],
  };

  readonly showLegend = true;
  readonly showXAxis = true;
  readonly showYAxis = true;
  readonly showXAxisLabel = false;
  readonly showYAxisLabel = false;
  readonly autoScale = true;

  private formatDate(iso: string): string {
    const date = new Date(iso);
    return `${String(date.getDate()).padStart(2, '0')}/${String(date.getMonth() + 1).padStart(2, '0')}`;
  }
}
