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

const COUNTRIES = ['United States', 'Canada', 'Mexico', 'Other'] as const;

const DESCRIBE_OPTIONS = [
  'End User',
  'Dealer',
  'Systems Integrator',
  'Value Added Reseller',
  'Distributor',
] as const;

const TERMINAL_TYPES = [
  'JTA-50PC',
  'JTA-100PC',
  'JTA-150 FaceScan',
  'JTA-250PC',
  'Fingerprint Reader',
] as const;

const CONNECTION_TYPES = ['Direct Connect (RS232)', 'Direct Connect (RS422/485)', 'Modem', 'Ethernet (TCP/IP)', 'Unknown'] as const;

const SOFTWARE_VERSIONS = [
  'JTA Jupiter 8.2 or earlier',
  'JTA Jupiter 8.31',
  'JTA Jupiter 8.32',
  'JTA Jupiter 8.41',
  'JTA Jupiter 9.0',
  'JTA Jupiter 9.0 LVL',
  'JTA Jupiter 9.0 CS',
  'JTA Jupiter 1000SX',
  'JAS (Access Control) 6.0 or earlier',
  'JAS (Access Control) 7.0',
  'JAS (Access Control) 8.0',
] as const;

const YES_NO = ['Yes', 'No'] as const;

const CONTACT_PREFERENCES = ['Phone', 'Email', 'Postal Mail', 'No Preference'] as const;

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
const PHONE_PATTERN = /^[0-9+().\-\s]{7,40}$/;

/** Required, and spaces alone do not count. */
function notBlank(control: AbstractControl): ValidationErrors | null {
  return String(control.value ?? '').trim() ? null : { required: true };
}

/** Message shown when a pattern validator fails, keyed by control name. */
const PATTERN_MESSAGES: Record<string, string> = {
  email: 'Enter a valid email address.',
  phone: 'Enter a valid phone number.',
  fax: 'Enter a valid fax number.',
};

@Component({
  selector: 'app-request-an-rma',
  standalone: true,
  imports: [ReactiveFormsModule, FormStatus],
  templateUrl: './request-an-rma.html',
  styleUrl: './request-an-rma.css',
})
export class RequestAnRma {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(FormsApi);

  /** The form container, used to scroll to the status message after sending. */
  private readonly formContainer = viewChild<ElementRef<HTMLElement>>('formContainer');

  /** Submit progress and the message shown when a send fails. */
  readonly status = signal<SubmitState>('idle');
  readonly errorText = signal('');

  // Options used by the template
  readonly countries = COUNTRIES;
  readonly describeOptions = DESCRIBE_OPTIONS;
  readonly terminalTypes = TERMINAL_TYPES;
  readonly connectionTypes = CONNECTION_TYPES;
  readonly softwareVersions = SOFTWARE_VERSIONS;
  readonly yesNoOptions = YES_NO;
  readonly contactPreferences = CONTACT_PREFERENCES;

  readonly form = this.fb.nonNullable.group({
    /** Honeypot. Hidden from people; bots fill it in and the API drops the message. */
    website: [''],
    name: ['', [notBlank, Validators.maxLength(100)]],
    company: ['', [notBlank, Validators.maxLength(150)]],
    address: ['', [notBlank, Validators.maxLength(300)]],
    city: ['', [notBlank, Validators.maxLength(100)]],
    state: ['', [notBlank, Validators.maxLength(100)]],
    country: ['United States', Validators.required],
    phone: ['', Validators.pattern(PHONE_PATTERN)],
    fax: ['', Validators.pattern(PHONE_PATTERN)],
    email: ['', [notBlank, Validators.maxLength(200), Validators.pattern(EMAIL_PATTERN)]],
    describe: [''],
    terminalType: ['JTA-50PC'],
    connectionType: ['Direct Connect (RS232)'],
    externalDevices: ['', Validators.maxLength(200)],
    softwareVersion: ['JTA Jupiter 8.2 or earlier', Validators.required],
    reproduceError: ['Yes'],
    how: ['', Validators.maxLength(300)],
    problemDescription: ['', [notBlank, Validators.maxLength(3000)]],
    preferredContact: ['Phone'],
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
      return 'This field is required.';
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
      await this.api.submit('rma', {
        website: value.website,
        name: text(value.name),
        company: text(value.company),
        address: text(value.address),
        city: text(value.city),
        state: text(value.state),
        country: value.country,
        phone: text(value.phone),
        fax: text(value.fax),
        email: text(value.email),
        describe: value.describe,
        terminalType: value.terminalType,
        connectionType: value.connectionType,
        externalDevices: text(value.externalDevices),
        softwareVersion: value.softwareVersion,
        reproduceError: value.reproduceError,
        how: text(value.how),
        problemDescription: text(value.problemDescription),
        preferredContact: value.preferredContact,
      });
      this.form.reset();
      this.status.set('success');
    } catch (error) {
      this.errorText.set(this.api.errorMessage(error));
      this.status.set('error');
    }

    this.formContainer()?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }
}
