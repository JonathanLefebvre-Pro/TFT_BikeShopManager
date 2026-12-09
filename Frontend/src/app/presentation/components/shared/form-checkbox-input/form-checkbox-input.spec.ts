import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { form } from '@angular/forms/signals';
import { FormCheckboxInput } from './form-checkbox-input';

describe('FormCheckboxInput', () => {
  let component: FormCheckboxInput;
  let fixture: ComponentFixture<FormCheckboxInput>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormCheckboxInput],
    }).compileComponents();

    const field = TestBed.runInInjectionContext(() => form(signal<boolean>(false)));

    fixture = TestBed.createComponent(FormCheckboxInput);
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
