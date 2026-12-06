import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetails } from './models';

/** Turns an API error into one line to show the user. */
export function apiErrorMessage(err: unknown): string {
  if (err instanceof HttpErrorResponse) {
    const p = err.error as ProblemDetails | null;
    if (p?.detail) return p.detail;
    if (p?.errors) return Object.values(p.errors).flat()[0] ?? 'Please check your input.';
    if (err.status === 0) return 'Cannot reach the server.';
  }
  return 'Something went wrong. Please try again.';
}
