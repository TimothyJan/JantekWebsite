import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

export type FormKind = 'contact' | 'demo' | 'rma';
export type SubmitState = 'idle' | 'sending' | 'success' | 'error';

const GENERIC_ERROR =
  'We could not send your message. Please try again or call us at +1 (626) 350-4198.';

@Injectable({ providedIn: 'root' })
export class FormsApi {
  private readonly http = inject(HttpClient);

  /** Posts a form to the API. Resolves when the email was sent, rejects otherwise. */
  async submit(kind: FormKind, payload: object): Promise<void> {
    await firstValueFrom(this.http.post(`/api/forms/${kind}`, payload));
  }

  /** Visitor-friendly message for a failed submit. */
  errorMessage(error: unknown): string {
    if (!(error instanceof HttpErrorResponse)) {
      return GENERIC_ERROR;
    }
    switch (error.status) {
      case 0:
        return 'We could not reach the server. Please check your connection and try again.';
      case 400:
        return 'Some of the information was not accepted. Please review the form and try again.';
      case 429:
        return 'Too many submissions from your connection. Please wait a few minutes and try again.';
      default:
        return GENERIC_ERROR;
    }
  }
}
