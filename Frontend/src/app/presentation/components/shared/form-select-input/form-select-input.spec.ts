import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { form } from '@angular/forms/signals';
import { FormSelectInput } from './form-select-input';

describe('FormSelectInput', () => {
  let component: FormSelectInput;
  let fixture: ComponentFixture<FormSelectInput>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormSelectInput],
    }).compileComponents();

    const field = TestBed.runInInjectionContext(() => form(signal<number>(0)));

    fixture = TestBed.createComponent(FormSelectInput);
    fixture.componentRef.setInput('label', 'Label');
    fixture.componentRef.setInput('id', 'test-id');
    fixture.componentRef.setInput('options', ['Option']);
    fixture.componentRef.setInput('fieldState', field());
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
