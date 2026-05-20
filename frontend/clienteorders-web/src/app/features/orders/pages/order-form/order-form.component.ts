import { CommonModule } from '@angular/common';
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
import { FormArray, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ActivatedRoute, Router } from '@angular/router';

import { PageHeaderComponent } from '../../../../shared/components/page-header/page-header.component';
import { Customer } from '../../../customers/models/customer.model';
import { OrderItem } from '../../models/order-item.model';
import { CreateOrderRequest, OrderStatus } from '../../models/order.model';
import { OrdersApiService } from '../../services/orders-api.service';
import { CustomerAutocompleteComponent } from '../../shared/customer-autocomplete/customer-autocomplete.component';

interface OrderItemForm {
  productName: FormControl<string>;
  quantity: FormControl<number>;
  unitPrice: FormControl<number>;
}

interface OrderForm {
  customerId: FormControl<string>;
  orderDate: FormControl<Date>;
  notes: FormControl<string | null>;
  items: FormArray<FormGroup<OrderItemForm>>;
}

@Component({
  selector: 'app-order-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    CustomerAutocompleteComponent,
    PageHeaderComponent,
    MatButtonModule,
    MatCardModule,
    MatDatepickerModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatNativeDateModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './order-form.component.html',
  styleUrl: './order-form.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OrderFormComponent implements OnInit {
  private readonly api = inject(OrdersApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly snackbar = inject(MatSnackBar);

  private readonly orderId = signal<string | null>(this.route.snapshot.paramMap.get('id'));

  readonly isEditMode = computed(() => this.orderId() !== null);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly orderNumber = signal<string | null>(null);
  readonly totalAmount = signal(0);

  readonly form = new FormGroup<OrderForm>({
    customerId: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    orderDate: new FormControl(new Date(), {
      nonNullable: true,
      validators: [Validators.required],
    }),
    notes: new FormControl<string | null>(null, [Validators.maxLength(1000)]),
    items: new FormArray<FormGroup<OrderItemForm>>(
      [],
      [Validators.required, Validators.minLength(1)],
    ),
  });

  get items(): FormArray<FormGroup<OrderItemForm>> {
    return this.form.controls.items;
  }

  ngOnInit(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.recalculateTotal();
    });

    if (this.isEditMode()) {
      this.loadOrder();
      return;
    }

    this.addItem();
  }

  createItemGroup(item?: Partial<OrderItem>): FormGroup<OrderItemForm> {
    return new FormGroup<OrderItemForm>({
      productName: new FormControl(item?.productName ?? '', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(200)],
      }),
      quantity: new FormControl(item?.quantity ?? 1, {
        nonNullable: true,
        validators: [Validators.required, Validators.min(1)],
      }),
      unitPrice: new FormControl(item?.unitPrice ?? 0, {
        nonNullable: true,
        validators: [Validators.required, Validators.min(0)],
      }),
    });
  }

  addItem(): void {
    this.items.push(this.createItemGroup());
    this.recalculateTotal();
  }

  removeItem(index: number): void {
    if (this.items.length === 1) {
      return;
    }

    this.items.removeAt(index);
    this.recalculateTotal();
  }

  onCustomerSelected(customer: Customer | null): void {
    this.form.controls.customerId.setValue(customer?.id ?? '');
    this.form.controls.customerId.markAsTouched();
  }

  submit(): void {
    if (this.form.invalid || this.saving()) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const request = this.toRequest();
    const request$ = this.isEditMode()
      ? this.api.update(this.orderId()!, request)
      : this.api.create(request);

    request$.subscribe({
      next: (order) => {
        this.snackbar.open(this.isEditMode() ? 'Pedido actualizado.' : 'Pedido creado.', 'Cerrar', {
          duration: 3000,
        });
        void this.router.navigate(['/orders', order.id]);
      },
      error: () => {
        this.saving.set(false);
        this.snackbar.open('No se pudo guardar el pedido.', 'Cerrar', { duration: 5000 });
      },
    });
  }

  cancel(): void {
    const id = this.orderId();
    void this.router.navigate(id ? ['/orders', id] : ['/orders']);
  }

  itemSubtotal(item: FormGroup<OrderItemForm>): number {
    return item.controls.quantity.value * item.controls.unitPrice.value;
  }

  private loadOrder(): void {
    const id = this.orderId();
    if (!id) {
      return;
    }

    this.loading.set(true);
    this.api.getById(id).subscribe({
      next: (order) => {
        if (order.status !== OrderStatus.Pending) {
          void this.router.navigate(['/orders', order.id]);
          return;
        }

        this.orderNumber.set(order.orderNumber);
        this.form.patchValue({
          customerId: order.customerId,
          orderDate: new Date(order.orderDate),
          notes: order.notes,
        });
        this.items.clear();
        order.items.forEach((item) => this.items.push(this.createItemGroup(item)));
        this.recalculateTotal();
        this.loading.set(false);
      },
      error: () => {
        this.snackbar.open('No se pudo cargar el pedido.', 'Cerrar', { duration: 5000 });
        void this.router.navigate(['/orders']);
      },
    });
  }

  private toRequest(): CreateOrderRequest {
    const value = this.form.getRawValue();

    return {
      customerId: value.customerId,
      orderDate: value.orderDate.toISOString(),
      notes: value.notes?.trim() || null,
      items: value.items.map((item) => ({
        productName: item.productName.trim(),
        quantity: item.quantity,
        unitPrice: item.unitPrice,
      })),
    };
  }

  private recalculateTotal(): void {
    this.totalAmount.set(
      this.items.controls.reduce((sum, item) => sum + this.itemSubtotal(item), 0),
    );
  }
}
