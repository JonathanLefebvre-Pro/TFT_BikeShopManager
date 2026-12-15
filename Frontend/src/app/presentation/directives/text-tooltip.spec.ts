import { TestBed } from '@angular/core/testing';
import { TextTooltip } from './text-tooltip';

describe('TextTooltip', () => {
  it('should create an instance', () => {
    const directive = TestBed.runInInjectionContext(() => new TextTooltip());
    expect(directive).toBeTruthy();
  });
});
