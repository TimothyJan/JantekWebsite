import { Component, input } from '@angular/core';
import type { SubmitState } from '../../services/forms-api';

@Component({
  selector: 'app-form-status',
  templateUrl: './form-status.html',
  styleUrl: './form-status.css',
})
export class FormStatus {
  readonly state = input.required<SubmitState>();
  readonly errorMessage = input('');
  readonly successMessage = input('Thank you! Your message has been sent. We will be in touch shortly.');
}
