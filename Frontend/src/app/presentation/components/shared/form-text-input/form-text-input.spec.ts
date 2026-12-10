import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { form, required } from '@angular/forms/signals';
import { FormTextInput } from './form-text-input';

describe('FormTextInput', () => {
  let component: FormTextInput;
  let fixture: ComponentFixture<FormTextInput>;

  const createWith = async (isRequired: boolean) => {
    const field = TestBed.runInInjectionContext(() =>
      form(signal<string>(''), (path) => {
        if (isRequired) required(path);
      }),
    );

    fixture = TestBed.createComponent(FormTextInput);
    fixture.componentRef.setInput('label', 'Label');
    fixture.componentRef.setInput('id', 'test-id');
    fixture.componentRef.setInput('field', field);
    fixture.componentRef.setInput('fieldState', field());
    component = fixture.componentInstance;
    await fixture.whenStable();
  };

  const requiredMark = () => (fixture.nativeElement.querySelector('.required-mark') as HTMLElement).textContent?.trim();

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormTextInput],
    }).compileComponents();
  });

  it('should create', async () => {
    await createWith(false);
    expect(component).toBeTruthy();
  });

  it('should display a red asterisk for a required field', async () => {
    await createWith(true);
    expect(requiredMark()).toBe('*');
  });

  it('should not display an asterisk for an optional field', async () => {
    await createWith(false);
    expect(requiredMark()).toBe('');
  });
});
