import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import {
  MatAutocompleteModule,
  MatAutocompleteSelectedEvent,
} from '@angular/material/autocomplete';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { debounceTime, distinctUntilChanged, finalize, switchMap } from 'rxjs';

import { Customer } from '../../../customers/models/customer.model';
import { CustomersApiService } from '../../../customers/services/customers-api.service';

@Component({
  selector: 'app-customer-autocomplete',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatAutocompleteModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './customer-autocomplete.component.html',
  styleUrl: './customer-autocomplete.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CustomerAutocompleteComponent implements OnInit {
  private readonly api = inject(CustomersApiService);
  private readonly destroyRef = inject(DestroyRef);

  readonly initialCustomerId = input<string | null>(null);
  readonly placeholder = input('Seleccionar cliente');
  readonly required = input(false);
  readonly customerSelected = output<Customer | null>();

  readonly searchControl = new FormControl<string | Customer>('', { nonNullable: true });
  readonly results = signal<Customer[]>([]);
  readonly loading = signal(false);

  ngOnInit(): void {
    this.searchControl.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap((value) => {
          const search = typeof value === 'string' ? value : value.fullName;
          this.loading.set(true);
          return this.api
            .getAll({
              page: 1,
              pageSize: 10,
              search,
              includeInactive: false,
              sortBy: 'firstName',
              sortDir: 'asc',
            })
            .pipe(finalize(() => this.loading.set(false)));
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((result) => this.results.set(result.items));

    const initialCustomerId = this.initialCustomerId();
    if (initialCustomerId) {
      this.api.getById(initialCustomerId).subscribe((customer) => {
        this.searchControl.setValue(customer, { emitEvent: false });
        this.customerSelected.emit(customer);
      });
    } else {
      this.searchControl.setValue('', { emitEvent: true });
    }
  }

  displayCustomer(customer: Customer | string | null): string {
    if (!customer) {
      return '';
    }

    return typeof customer === 'string' ? customer : customer.fullName;
  }

  onSelect(event: MatAutocompleteSelectedEvent): void {
    this.customerSelected.emit(event.option.value as Customer);
  }

  onBlur(): void {
    const value = this.searchControl.value;
    if (typeof value === 'string' && value.trim() === '') {
      this.customerSelected.emit(null);
    }
  }
}
