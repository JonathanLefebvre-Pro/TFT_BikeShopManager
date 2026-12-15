import { HttpErrorResponse } from '@angular/common/http';
import {
  DEFAULT_ERROR_MESSAGE,
  FORBIDDEN_ERROR_MESSAGE,
  getAlreadyExistsMessage,
  getApiErrorCode,
  getApiValidationMessages,
  getDeleteErrorMessage,
  getEanAlreadyExistsMessage,
  getErrorMessage,
  getSaveErrorMessage,
  isAlreadyExistsError,
  isForbiddenError,
  isInUseError,
} from './api-error-utility';

const httpError = (status: number, error: unknown) => new HttpErrorResponse({ status, error });

// Bodies copied from real API responses (2026-12-09).
const alreadyExists = httpError(409, { code: 'StockCategoryError.AlreadyExists', message: 'Category already exists !' });
const inUse = httpError(409, {
  code: 'StockCategoryError.InUse',
  message: 'Category is used by 1 Categories !',
  errors: { Categories: ['1'], BikeModels: ['2'] },
});
const validation = httpError(422, {
  code: 'StockCategoryError.ValidationError',
  message: 'Category entity validation failed !',
  errors: { ParentCategoryId: ['ParentCategory must belong to the same domain.'] },
});

// 400 ProblemDetails returned by the DTO validators (real response, 2026-12-09).
const dtoValidation = httpError(400, {
  title: 'One or more validation errors occurred.',
  status: 400,
  errors: { EAN: ['EAN check digit is invalid.'] },
});

// 403 returned by the [Authorize] rules of the API (no body).
const forbidden = httpError(403, null);

describe('api-error-utility', () => {
  it('detects a 403 and returns the forbidden message', () => {
    expect(isForbiddenError(forbidden)).toBe(true);
    expect(isForbiddenError(alreadyExists)).toBe(false);
    expect(getErrorMessage(forbidden)).toBe(FORBIDDEN_ERROR_MESSAGE);
    expect(getErrorMessage(httpError(500, null))).toBe(DEFAULT_ERROR_MESSAGE);
    expect(getErrorMessage(new Error('x'))).toBe(DEFAULT_ERROR_MESSAGE);
  });

  it('returns the forbidden message for a forbidden save or delete', () => {
    expect(getSaveErrorMessage(forbidden)).toBe(FORBIDDEN_ERROR_MESSAGE);
    expect(getDeleteErrorMessage(forbidden, 'Trek')).toBe(FORBIDDEN_ERROR_MESSAGE);
  });

  it('should read the business error code', () => {
    expect(getApiErrorCode(alreadyExists)).toBe('StockCategoryError.AlreadyExists');
    expect(getApiErrorCode(httpError(500, 'Server error'))).toBeNull();
    expect(getApiErrorCode(new Error('not http'))).toBeNull();
  });

  it('should tell AlreadyExists and InUse conflicts apart', () => {
    expect(isAlreadyExistsError(alreadyExists)).toBe(true);
    expect(isAlreadyExistsError(inUse)).toBe(false);
    expect(isInUseError(inUse)).toBe(true);
    expect(isInUseError(alreadyExists)).toBe(false);
  });

  it('should flatten the validation messages of a 422', () => {
    expect(getApiValidationMessages(validation)).toEqual(['ParentCategory must belong to the same domain.']);
    expect(getApiValidationMessages(inUse)).toEqual([]);
  });

  it('should flatten the validation messages of a 400 ProblemDetails', () => {
    expect(getApiValidationMessages(dtoValidation)).toEqual(['EAN check digit is invalid.']);
    expect(getSaveErrorMessage(dtoValidation)).toBe('EAN check digit is invalid.');
  });

  it('should build a readable delete error message', () => {
    expect(getDeleteErrorMessage(inUse, 'Road')).toBe(
      '"Road" cannot be deleted : it is still used by 1 categories, 2 bike models !',
    );
    expect(getDeleteErrorMessage(httpError(500, null), 'Road')).toBe(DEFAULT_ERROR_MESSAGE);
  });

  it('should build the EAN already exists message', () => {
    expect(getEanAlreadyExistsMessage('article', '3012345678902')).toBe(
      'The EAN "3012345678902" is already used by another article !',
    );
    expect(getEanAlreadyExistsMessage('bike model', null)).toBe('This bike model already exists !');
  });

  it('should build a save error message', () => {
    expect(getSaveErrorMessage(validation)).toBe('ParentCategory must belong to the same domain.');
    expect(getSaveErrorMessage(httpError(500, null))).toBe(DEFAULT_ERROR_MESSAGE);
  });

  it('should build a duplicate message from any 409 except InUse', () => {
    expect(getAlreadyExistsMessage(alreadyExists, 'category')).toBe('Category already exists !');
    expect(getAlreadyExistsMessage(httpError(409, null), 'customer')).toBe('This customer already exists !');
    expect(getAlreadyExistsMessage(inUse, 'category')).toBeNull();
    expect(getAlreadyExistsMessage(validation, 'category')).toBeNull();
  });
});
