import { Component, ElementRef, inject, signal, viewChild } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { FormStatus } from '../../components/form-status/form-status';
import { FormsApi, type SubmitState } from '../../services/forms-api';

const EMPLOYEE_RANGES = ['0-49', '50-99', '100-4999', '5000-9999', '10000+'] as const;

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
const PHONE_PATTERN = /^[0-9+().\-\s]{7,40}$/;
const ZIP_PATTERN = /^[A-Za-z0-9\s-]{3,20}$/;

/** Required, and spaces alone do not count. */
function notBlank(control: AbstractControl): ValidationErrors | null {
  return String(control.value ?? '').trim() ? null : { required: true };
}

/** Message shown when a pattern validator fails, keyed by control name. */
const PATTERN_MESSAGES: Record<string, string> = {
  email: 'Enter a valid email address.',
  phone: 'Enter a valid phone number.',
  zipCode: 'Enter a valid zip/postal code.',
};

@Component({
  selector: 'app-demo',
  imports: [ReactiveFormsModule, FormStatus],
  templateUrl: './demo.html',
  styleUrl: './demo.css',
})
export class Demo {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(FormsApi);

  /** The form card, used to scroll to the status message after sending. */
  private readonly formCard = viewChild<ElementRef<HTMLElement>>('formCard');

  readonly employeeRanges = EMPLOYEE_RANGES;

  /** Submit progress and the message shown when a send fails. */
  readonly status = signal<SubmitState>('idle');
  readonly errorText = signal('');

  readonly form = this.fb.nonNullable.group({
    /** Honeypot. Hidden from people; bots fill it in and the API drops the message. */
    website: [''],
    isClient: ['', Validators.required],
    companyName: ['', [notBlank, Validators.maxLength(150)]],
    firstName: ['', Validators.maxLength(100)],
    lastName: ['', Validators.maxLength(100)],
    role: ['', [notBlank, Validators.maxLength(100)]],
    email: ['', [notBlank, Validators.maxLength(200), Validators.pattern(EMAIL_PATTERN)]],
    employees: ['0-49'],
    zipCode: ['', [notBlank, Validators.pattern(ZIP_PATTERN)]],
    phone: ['', [notBlank, Validators.pattern(PHONE_PATTERN)]],
    comments: ['', [notBlank, Validators.maxLength(2000)]],
    subscribe: [false],
  });

  /** True when a field is invalid and has been touched (or the form was submitted). */
  hasError(name: string): boolean {
    const control = this.form.get(name);
    return !!control && control.invalid && control.touched;
  }

  errorMessage(name: string): string {
    const errors = this.form.get(name)?.errors;
    if (!errors) {
      return '';
    }
    if (errors['required']) {
      return name === 'isClient' ? 'Please select Yes or No.' : 'This field is required.';
    }
    if (errors['pattern']) {
      return PATTERN_MESSAGES[name] ?? 'Invalid value.';
    }
    if (errors['maxlength']) {
      return `Maximum ${errors['maxlength'].requiredLength} characters.`;
    }
    return 'Invalid value.';
  }

  async onSubmit(): Promise<void> {
    if (this.status() === 'sending') {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const text = (v: string) => v.trim();

    this.status.set('sending');
    try {
      await this.api.submit('demo', {
        website: value.website,
        isClient: value.isClient,
        companyName: text(value.companyName),
        firstName: text(value.firstName),
        lastName: text(value.lastName),
        role: text(value.role),
        email: text(value.email),
        employees: value.employees,
        zipCode: text(value.zipCode),
        phone: text(value.phone),
        comments: text(value.comments),
        subscribe: value.subscribe,
      });
      this.form.reset();
      this.status.set('success');
    } catch (error) {
      this.errorText.set(this.api.errorMessage(error));
      this.status.set('error');
    }

    this.formCard()?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }
}
