import { HttpErrorResponse } from '@angular/common/http';
import { getApiErrorCode, isAlreadyExistsError } from './api-error-utility';

const httpError = (status: number, error: unknown) => new HttpErrorResponse({ status, error });

describe('api-error-utility', () => {
  it('should read the business error code', () => {
    const error = httpError(409, { code: 'StockBrandError.AlreadyExists', message: 'Brand already exists !' });
    expect(getApiErrorCode(error)).toBe('StockBrandError.AlreadyExists');
  });

  it('should return null when there is no code', () => {
    expect(getApiErrorCode(httpError(500, 'Server error'))).toBeNull();
    expect(getApiErrorCode(new Error('not http'))).toBeNull();
  });

  it('should detect an AlreadyExists conflict', () => {
    expect(isAlreadyExistsError(httpError(409, { code: 'StockVatRateError.AlreadyExists', message: '' }))).toBe(true);
  });

  it('should not detect other errors as AlreadyExists', () => {
    expect(isAlreadyExistsError(httpError(409, { code: 'StockBrandError.InUse', message: '' }))).toBe(false);
    expect(isAlreadyExistsError(httpError(400, { code: 'StockBrandError.AlreadyExists', message: '' }))).toBe(false);
  });
});
