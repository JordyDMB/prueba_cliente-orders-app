export interface DashboardStatistics {
  totalOrders: number;
  pendingOrders: number;
  completedOrders: number;
  cancelledOrders: number;
  activeCustomers: number;
  totalAmount: number;
  dailyActivity: DailyOrderActivity[];
  monthlyActivity: MonthlyOrderActivity[];
}

export interface DailyOrderActivity {
  date: string;
  ordersCount: number;
  totalAmount: number;
}

export interface MonthlyOrderActivity {
  year: number;
  month: number;
  label: string;
  ordersCount: number;
  totalAmount: number;
}

export interface OrdersByStatus {
  pending: number;
  completed: number;
  cancelled: number;
}

export interface DashboardQuery {
  dateFrom?: string;
  dateTo?: string;
}
