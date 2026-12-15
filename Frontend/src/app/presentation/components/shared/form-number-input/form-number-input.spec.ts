import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { form } from '@angular/forms/signals';
import { FormNumberInput } from './form-number-input';

describe('FormNumberInput', () => {
  let component: FormNumberInput;
  let fixture: ComponentFixture<FormNumberInput>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormNumberInput],
    }).compileComponents();

    const field = TestBed.runInInjectionContext(() => form(signal<number>(0)));

    fixture = TestBed.createComponent(FormNumberInput);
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
