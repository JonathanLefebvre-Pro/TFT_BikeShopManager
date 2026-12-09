import { HttpErrorResponse } from '@angular/common/http';
import { ApiErrorDto } from '@appCore/dtos/shared/apiErrorDto';

// Reads the business error code ("<Entity>Error.<Reason>") from an HTTP error, or null.
export function getApiErrorCode(error: unknown): string | null {
  if (!(error instanceof HttpErrorResponse)) return null;
  const body = error.error as Partial<ApiErrorDto> | null;
  return typeof body?.code === 'string' ? body.code : null;
}

// 409 "<Entity>Error.AlreadyExists" : unique field (name, label...) already used by another record.
export function isAlreadyExistsError(error: unknown): boolean {
  return (
    error instanceof HttpErrorResponse &&
    error.status === 409 &&
    (getApiErrorCode(error)?.endsWith('.AlreadyExists') ?? false)
  );
}
