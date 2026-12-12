import { Component, ElementRef, inject, signal, viewChild } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { FormStatus } from '../../components/form-status/form-status';
import { FormsApi, type SubmitState } from '../../services/forms-api';

// ---------------------------------------------------------------------------
// Dropdown and checkbox options
// ---------------------------------------------------------------------------
const SALUTATIONS = ['Mr.', 'Mrs.', 'Ms.', 'Dr.'] as const;

const COUNTRIES = ['United States', 'Canada', 'Mexico', 'Other'] as const;

const DESCRIBE_OPTIONS = [
  'End User',
  'Dealer',
  'Systems Integrator',
  'Value Added Reseller',
  'Distributor',
  'Rep/Agent',
  'OEM',
] as const;

const DEVICES = [
  'Swipe Card Reader',
  'PC Punch',
  'Proximity Reader',
  'Phone Punch',
  'Fingerprint Reader',
  'Web Punch',
  'Hand Reader',
  'Face Reader',
] as const;

const PAY_PERIODS = ['Weekly', 'Bi-Weekly', 'Semi-Monthly', 'Monthly', 'Other'] as const;

const SQL_SERVERS = [
  'Microsoft SQL Server 6.0 or earlier',
  'Microsoft SQL Server 6.5',
  'Microsoft SQL Server 7.0',
  'Microsoft SQL Server 2000',
  'Microsoft SQL Server 2005',
  'Microsoft SQL Server 2008',
  'Microsoft SQL Server 2008 R2',
  'Microsoft SQL Server 2012 (or later)',
  'MySQL',
  'PostgreSQL',
  'Other SQL Server',
  'Do not have one',
] as const;

const SQL_PLATFORMS = [
  'Windows NT',
  'Windows 2000',
  'Windows XP',
  'Windows Vista',
  'Windows 7',
  'Windows 8',
  'Windows 8.1',
  'Windows 10',
  'Windows Server 2003',
  'Windows Server 2003 R2',
  'Windows Server 2008',
  'Windows Server 2008 R2',
  'Windows Server 2012',
  'Windows Server 2012 R2',
  'Windows Server 2016',
  'Windows 9x/Me',
  'Linux',
  'FreeBSD',
  'Other',
  'Unknown',
] as const;

const DOOR_LOCATIONS = ['Inside Only', 'Outside Only', 'Inside and Outside'] as const;

const SYSTEM_TYPES = ['PC Based', 'Standalone', 'Undecided'] as const;

const MARKETS = [
  'Airports',
  'Banks',
  'Corrections',
  'Government',
  'Healthcare',
  'Health Clubs',
  'Hotels/Resorts',
  'Internet Data Centers',
  'K-12 Schools',
  'Manufacturing',
  'Restaurants',
  'Retail',
  'Transportation',
  'Universities',
] as const;

const CONTACT_PREFERENCES = ['Phone', 'Email', 'Postal Mail', 'No Preference'] as const;

// ---------------------------------------------------------------------------
// Validation rules
// ---------------------------------------------------------------------------
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
const PHONE_PATTERN = /^[0-9+().\-\s]{7,40}$/;
const ZIP_PATTERN = /^[A-Za-z0-9\s-]{3,20}$/;
const WHOLE_NUMBER_PATTERN = /^\d{1,6}$/;

/** Required, and spaces alone do not count. */
function notBlank(control: AbstractControl): ValidationErrors | null {
  return String(control.value ?? '').trim() ? null : { required: true };
}

const WHOLE_NUMBER_MESSAGE = 'Enter a whole number.';

/** Message shown when a pattern validator fails, keyed by control path. */
const PATTERN_MESSAGES: Record<string, string> = {
  'basicInfo.email': 'Enter a valid email address.',
  'basicInfo.phone': 'Enter a valid phone number.',
  'basicInfo.fax': 'Enter a valid fax number.',
  'basicInfo.zip': 'Enter a valid zip/postal code.',
  'timeAttendance.employees': WHOLE_NUMBER_MESSAGE,
  'timeAttendance.timeClocks': WHOLE_NUMBER_MESSAGE,
  'timeAttendance.sites': WHOLE_NUMBER_MESSAGE,
  'timeAttendance.softwareUsers': WHOLE_NUMBER_MESSAGE,
  'accessControl.doors': WHOLE_NUMBER_MESSAGE,
  'accessControl.cardUsers': WHOLE_NUMBER_MESSAGE,
};

@Component({
  selector: 'app-contact-us',
  standalone: true,
  imports: [RouterLink, ReactiveFormsModule, FormStatus],
  templateUrl: './contact-us.html',
  styleUrl: './contact-us.css',
})
export class ContactUs {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(FormsApi);

  /** The form card, used to scroll back to the top of the form when the step changes. */
  private readonly formCard = viewChild<ElementRef<HTMLElement>>('formCard');

  /** Current step: 1 = Basic Info, 2 = Time & Attendance, 3 = Access Control. */
  readonly step = signal(1);

  /** Submit progress and the message shown when a send fails. */
  readonly status = signal<SubmitState>('idle');
  readonly errorText = signal('');

  // Options used by the template
  readonly salutations = SALUTATIONS;
  readonly countries = COUNTRIES;
  readonly describeOptions = DESCRIBE_OPTIONS;
  readonly devices = DEVICES;
  readonly payPeriods = PAY_PERIODS;
  readonly sqlServers = SQL_SERVERS;
  readonly sqlPlatforms = SQL_PLATFORMS;
  readonly doorLocations = DOOR_LOCATIONS;
  readonly systemTypes = SYSTEM_TYPES;
  readonly markets = MARKETS;
  readonly contactPreferences = CONTACT_PREFERENCES;

  readonly form = this.fb.nonNullable.group({
    /** Honeypot. Hidden from people; bots fill it in and the API drops the message. */
    website: [''],
    basicInfo: this.fb.nonNullable.group({
      salutation: ['Mr.'],
      name: ['', [notBlank, Validators.maxLength(100)]],
      title: ['', Validators.maxLength(100)],
      company: ['', [notBlank, Validators.maxLength(150)]],
      address: ['', Validators.maxLength(300)],
      city: ['', Validators.maxLength(100)],
      state: ['', Validators.maxLength(100)],
      zip: ['', Validators.pattern(ZIP_PATTERN)],
      country: ['United States'],
      phone: ['', Validators.pattern(PHONE_PATTERN)],
      fax: ['', Validators.pattern(PHONE_PATTERN)],
      email: ['', [notBlank, Validators.maxLength(200), Validators.pattern(EMAIL_PATTERN)]],
      describes: [''],
    }),
    timeAttendance: this.fb.nonNullable.group({
      employees: ['', Validators.pattern(WHOLE_NUMBER_PATTERN)],
      payrollProvider: ['', Validators.maxLength(150)],
      timeClocks: ['', Validators.pattern(WHOLE_NUMBER_PATTERN)],
      sites: ['', Validators.pattern(WHOLE_NUMBER_PATTERN)],
      devices: this.checkboxGroup(DEVICES),
      softwareUsers: ['', Validators.pattern(WHOLE_NUMBER_PATTERN)],
      payPeriod: [''],
      sqlServer: [''],
      sqlPlatform: [''],
    }),
    accessControl: this.fb.nonNullable.group({
      doors: ['', Validators.pattern(WHOLE_NUMBER_PATTERN)],
      doorLocation: [''],
      cardUsers: ['', Validators.pattern(WHOLE_NUMBER_PATTERN)],
      systemType: [''],
      markets: this.checkboxGroup(MARKETS),
      contactPreference: [''],
      notes: ['', Validators.maxLength(2000)],
    }),
  });

  /** Builds a group with one boolean control per checkbox option. */
  private checkboxGroup(options: readonly string[]): FormGroup<Record<string, FormControl<boolean>>> {
    const group = new FormGroup<Record<string, FormControl<boolean>>>({});
    for (const option of options) {
      group.addControl(option, new FormControl(false, { nonNullable: true }));
    }
    return group;
  }

  /** The group that belongs to the step currently on screen. */
  private currentGroup(): FormGroup {
    const { basicInfo, timeAttendance, accessControl } = this.form.controls;
    const step = this.step();
    return step === 1 ? basicInfo : step === 2 ? timeAttendance : accessControl;
  }

  /** True when a field is invalid and has been touched (or the step was submitted). */
  hasError(path: string): boolean {
    const control = this.form.get(path);
    return !!control && control.invalid && control.touched;
  }

  errorMessage(path: string): string {
    const errors = this.form.get(path)?.errors;
    if (!errors) {
      return '';
    }
    if (errors['required']) {
      return 'This field is required.';
    }
    if (errors['pattern']) {
      return PATTERN_MESSAGES[path] ?? 'Invalid value.';
    }
    if (errors['maxlength']) {
      return `Maximum ${errors['maxlength'].requiredLength} characters.`;
    }
    return 'Invalid value.';
  }

  previous(): void {
    this.goToStep(Math.max(1, this.step() - 1));
  }

  /** Next on steps 1-2, Send on step 3. */
  async onSubmit(): Promise<void> {
    if (this.step() < 3) {
      const group = this.currentGroup();
      if (group.invalid) {
        group.markAllAsTouched();
        return;
      }
      this.goToStep(this.step() + 1);
      return;
    }

    if (this.status() === 'sending') {
      return;
    }

    // Final step: every step must be valid before sending
    const { basicInfo, timeAttendance, accessControl } = this.form.controls;
    const firstInvalidStep = [basicInfo, timeAttendance, accessControl].findIndex(group => group.invalid);
    if (firstInvalidStep !== -1) {
      this.form.markAllAsTouched();
      this.goToStep(firstInvalidStep + 1);
      return;
    }

    this.status.set('sending');
    try {
      await this.api.submit('contact', this.buildPayload());
      this.form.reset();
      this.step.set(1);
      this.status.set('success');
    } catch (error) {
      this.errorText.set(this.api.errorMessage(error));
      this.status.set('error');
    }
    this.scrollToCard();
  }

  private goToStep(step: number): void {
    this.step.set(step);
    this.scrollToCard();
  }

  private scrollToCard(): void {
    this.formCard()?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }

  private buildPayload() {
    const { website, basicInfo: b, timeAttendance: t, accessControl: a } = this.form.getRawValue();
    const text = (value: string) => value.trim();
    const checked = (group: Record<string, boolean>) => Object.keys(group).filter(key => group[key]);

    return {
      website,
      basicInfo: {
        salutation: b.salutation,
        name: text(b.name),
        title: text(b.title),
        company: text(b.company),
        address: text(b.address),
        city: text(b.city),
        state: text(b.state),
        zip: text(b.zip),
        country: b.country,
        phone: text(b.phone),
        fax: text(b.fax),
        email: text(b.email),
        describes: b.describes,
      },
      timeAttendance: {
        employeesToMonitor: text(t.employees),
        payrollProvider: text(t.payrollProvider),
        timeClocks: text(t.timeClocks),
        sites: text(t.sites),
        dataCollectionDevices: checked(t.devices),
        softwareUsers: text(t.softwareUsers),
        payPeriod: t.payPeriod,
        sqlServer: t.sqlServer,
        sqlPlatform: t.sqlPlatform,
      },
      accessControl: {
        doors: text(a.doors),
        doorLocation: a.doorLocation,
        cardUsers: text(a.cardUsers),
        systemType: a.systemType,
        markets: checked(a.markets),
        contactPreference: a.contactPreference,
        notes: text(a.notes),
      },
    };
  }
}
