import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { ApiError } from '../../../../core/models/api-error.model';
import { CreateCustomerRequest, Customer } from '../../models/customer.model';
import { CustomersApiService } from '../../services/customers-api.service';

export interface CustomerFormDialogData {
  mode: 'create' | 'edit';
  customer?: Customer;
}

@Component({
  selector: 'app-customer-form-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './customer-form-dialog.component.html',
  styleUrl: './customer-form-dialog.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CustomerFormDialogComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(CustomersApiService);
  private readonly dialogRef = inject(MatDialogRef<CustomerFormDialogComponent>);

  readonly data = inject<CustomerFormDialogData>(MAT_DIALOG_DATA);
  readonly loading = signal(false);
  readonly isEditMode = this.data.mode === 'edit';

  readonly form = this.fb.nonNullable.group({
    firstName: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    phone: ['', [Validators.required, Validators.maxLength(30)]],
    documentNumber: [
      '',
      [
        Validators.required,
        Validators.minLength(10),
        Validators.maxLength(13),
        Validators.pattern(/^\d+$/),
      ],
    ],
    address: ['', [Validators.maxLength(300)]],
  });

  ngOnInit(): void {
    if (!this.isEditMode || !this.data.customer) {
      return;
    }

    this.form.patchValue({
      firstName: this.data.customer.firstName,
      lastName: this.data.customer.lastName,
      email: this.data.customer.email,
      phone: this.data.customer.phone,
      documentNumber: this.data.customer.documentNumber,
      address: this.data.customer.address ?? '',
    });
  }

  submit(): void {
    if (this.form.invalid || this.loading()) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.form.setErrors(null);

    const value = this.toRequest();
    const request$ =
      this.isEditMode && this.data.customer
        ? this.api.update(this.data.customer.id, {
            ...value,
            isActive: this.data.customer.isActive,
          })
        : this.api.create(value);

    request$.subscribe({
      next: (customer) => this.dialogRef.close(customer),
      error: (error: ApiError) => {
        this.loading.set(false);
        this.form.setErrors({
          server:
            error.status === 409
              ? (error.detail ?? 'Email o documento ya registrado.')
              : 'No se pudo guardar el cliente.',
        });
      },
    });
  }

  cancel(): void {
    this.dialogRef.close();
  }

  private toRequest(): CreateCustomerRequest {
    const value = this.form.getRawValue();
    const address = value.address.trim();

    return {
      firstName: value.firstName.trim(),
      lastName: value.lastName.trim(),
      email: value.email.trim(),
      phone: value.phone.trim(),
      documentNumber: value.documentNumber.trim(),
      address: address || null,
    };
  }
}
