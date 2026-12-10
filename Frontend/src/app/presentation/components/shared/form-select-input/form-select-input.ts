import { Component, computed, input } from '@angular/core';
import { FieldState } from '@angular/forms/signals';
import { SelectOption } from '@forms/models/shared/selectOption';

// <select> bound to a signal form field. Each option carries its real value (id, string, null...),
// the DOM only knows the option index. emptyOption, if given, is displayed first
// (ex : { value: null, label: 'None' } for an optional foreign key).
@Component({
  imports: [],
  selector: 'app-form-select-input',
  styleUrl: './form-select-input.scss',
  templateUrl: './form-select-input.html',
})
export class FormSelectInput<T> {
  label = input.required<string>();
  id = input.required<string>();
  fieldState = input.required<FieldState<T, string>>();
  options = input.required<readonly SelectOption<T>[]>();
  emptyOption = input<SelectOption<T> | null>(null);

  protected readonly allOptions = computed<readonly SelectOption<T>[]>(() => {
    const empty = this.emptyOption();
    return empty ? [empty, ...this.options()] : this.options();
  });

  protected readonly selectedIndex = computed(() =>
    this.allOptions().findIndex((option) => option.value === this.fieldState().value()),
  );

  protected handleChange(event: Event) {
    const option = this.allOptions()[Number((event.target as HTMLSelectElement).value)];
    if (option) this.fieldState().value.set(option.value);
  }
}
