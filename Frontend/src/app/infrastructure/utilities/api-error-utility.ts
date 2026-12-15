import { HttpErrorResponse } from '@angular/common/http';
import { ApiErrorDto } from '@appCore/dtos/shared/apiErrorDto';

export const DEFAULT_ERROR_MESSAGE: string = 'Something went wrong !';
export const FORBIDDEN_ERROR_MESSAGE: string = 'You are not allowed to do this action !';

function getApiErrorBody(error: unknown): Partial<ApiErrorDto> | null {
  if (!(error instanceof HttpErrorResponse)) return null;
  const body = error.error as Partial<ApiErrorDto> | null;
  return body !== null && typeof body === 'object' ? body : null;
}

function hasCodeReason(error: unknown, status: number, reason: string): boolean {
  return (
    error instanceof HttpErrorResponse &&
    error.status === status &&
    (getApiErrorCode(error)?.endsWith(`.${reason}`) ?? false)
  );
}

// Reads the business error code ("<Entity>Error.<Reason>") from an HTTP error, or null.
export function getApiErrorCode(error: unknown): string | null {
  const code = getApiErrorBody(error)?.code;
  return typeof code === 'string' ? code : null;
}

// 409 "<Entity>Error.AlreadyExists" : unique field (name, label...) already used by another record.
export function isAlreadyExistsError(error: unknown): boolean {
  return hasCodeReason(error, 409, 'AlreadyExists');
}

// 409 "<Entity>Error.InUse" : the record is still referenced and cannot be deleted.
export function isInUseError(error: unknown): boolean {
  return hasCodeReason(error, 409, 'InUse');
}

// 403 : the role of the user is not allowed to call this endpoint (API [Authorize] rules).
export function isForbiddenError(error: unknown): boolean {
  return error instanceof HttpErrorResponse && error.status === 403;
}

// Generic message for an error without a more specific handling : forbidden message on a 403, else the default one.
export function getErrorMessage(error: unknown): string {
  return isForbiddenError(error) ? FORBIDDEN_ERROR_MESSAGE : DEFAULT_ERROR_MESSAGE;
}

// Flattened messages of "errors" for the two validation formats of the API :
// - 422 "<Entity>Error.ValidationError" (business rules), ex : ["ParentCategory must belong to the same domain."]
// - 400 ASP.NET ProblemDetails (DTO validators), ex : {"title":"One or more validation errors occurred.","errors":{"EAN":["EAN check digit is invalid."]}}
export function getApiValidationMessages(error: unknown): string[] {
  const isBusinessValidation = hasCodeReason(error, 422, 'ValidationError');
  const isDtoValidation = error instanceof HttpErrorResponse && error.status === 400;
  if (!isBusinessValidation && !isDtoValidation) return [];
  return Object.values(getApiErrorBody(error)?.errors ?? {}).flat();
}

// "InUse" details, ex : {"Categories":["1"],"BikeModels":["2"]} => "1 categories, 2 bike models".
export function getApiInUseDetails(error: unknown): string {
  return Object.entries(getApiErrorBody(error)?.errors ?? {})
    .map(([entity, counts]) => `${counts.join(', ')} ${entity.replace(/([a-z])([A-Z])/g, '$1 $2').toLowerCase()}`)
    .join(', ');
}

// Message displayed by a list page when a delete fails.
export function getDeleteErrorMessage(error: unknown, displayName: string): string {
  if (!isInUseError(error)) return getErrorMessage(error);
  const details = getApiInUseDetails(error);
  return details === ''
    ? `"${displayName}" is still used and cannot be deleted !`
    : `"${displayName}" cannot be deleted : it is still used by ${details} !`;
}

// 409 AlreadyExists for a resource whose only unique key is the EAN (SQL : UX_Articles_EAN, UX_BikeModels_EAN,
// unique only when the EAN is not null). Same message for add and edit.
export function getEanAlreadyExistsMessage(resourceLabel: string, ean: string | null): string {
  return ean
    ? `The EAN "${ean}" is already used by another ${resourceLabel} !`
    : `This ${resourceLabel} already exists !`;
}

// 409 Conflict on an add / edit (duplicate record) : the API message when it gives one, else a generic one.
// Any 409 that is not an "InUse" is read as a duplicate, whatever the exact code ("<Entity>Error.AlreadyExists",
// "UserError.EmailAlreadyUsed"...).
export function getAlreadyExistsMessage(error: unknown, resourceLabel: string): string | null {
  if (!(error instanceof HttpErrorResponse) || error.status !== 409 || isInUseError(error)) return null;
  const message = getApiErrorBody(error)?.message;
  return typeof message === 'string' && message.trim() !== '' ? message : `This ${resourceLabel} already exists !`;
}

// Message displayed by an add / edit panel : validation messages of a 400 / 422, else the generic message.
export function getSaveErrorMessage(error: unknown): string {
  const messages = getApiValidationMessages(error);
  return messages.length > 0 ? messages.join(' ') : getErrorMessage(error);
}
