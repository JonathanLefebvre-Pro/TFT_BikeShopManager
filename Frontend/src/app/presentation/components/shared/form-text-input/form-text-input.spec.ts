import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { form } from '@angular/forms/signals';
import { FormTextInput } from './form-text-input';

describe('FormTextInput', () => {
  let component: FormTextInput;
  let fixture: ComponentFixture<FormTextInput>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormTextInput],
    }).compileComponents();

    const field = TestBed.runInInjectionContext(() => form(signal<string>('')));

    fixture = TestBed.createComponent(FormTextInput);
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
