import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { form } from '@angular/forms/signals';
import { FormDateInput } from './form-date-input';

describe('FormDateInput', () => {
  let component: FormDateInput;
  let fixture: ComponentFixture<FormDateInput>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormDateInput],
    }).compileComponents();

    const field = TestBed.runInInjectionContext(() => form(signal<Date | string | null>(null)));

    fixture = TestBed.createComponent(FormDateInput);
    fixture.componentRef.setInput('label', 'Label');
    fixture.componentRef.setInput('id', 'test-id');
    fixture.componentRef.setInput('field', field);
    fixture.componentRef.setInput('fieldState', field());
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
