import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { form } from '@angular/forms/signals';
import { FormSelectInput } from './form-select-input';

describe('FormSelectInput', () => {
  let fixture: ComponentFixture<FormSelectInput<number | null>>;
  let model: ReturnType<typeof signal<number | null>>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormSelectInput],
    }).compileComponents();

    model = signal<number | null>(12);
    const field = TestBed.runInInjectionContext(() => form(model));

    fixture = TestBed.createComponent(FormSelectInput<number | null>);
    fixture.componentRef.setInput('label', 'Label');
    fixture.componentRef.setInput('id', 'test-id');
    fixture.componentRef.setInput('options', [
      { value: 5, label: 'Five' },
      { value: 12, label: 'Twelve' },
    ]);
    fixture.componentRef.setInput('emptyOption', { value: null, label: 'None' });
    fixture.componentRef.setInput('fieldState', field());
    await fixture.whenStable();
  });

  const select = () => fixture.nativeElement.querySelector('select') as HTMLSelectElement;

  it('should create', () => {
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should select the option matching the field value (not its position)', () => {
    expect(select().options[select().selectedIndex].text).toBe('Twelve');
  });

  it('should write the real option value into the field', () => {
    select().value = '1';
    select().dispatchEvent(new Event('change'));
    expect(model()).toBe(5);

    select().value = '0';
    select().dispatchEvent(new Event('change'));
    expect(model()).toBeNull();
  });
});
