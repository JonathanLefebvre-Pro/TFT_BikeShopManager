import { Component, input } from '@angular/core';
import { FieldState, FieldTree, FormField } from '@angular/forms/signals';

// <input type="number"> bound to a number or number | null signal form field :
// the browser writes null when the input is emptied (optional field such as a max quantity).
@Component({
  imports: [FormField],
  selector: 'app-form-number-input',
  styleUrl: './form-number-input.scss',
  templateUrl: './form-number-input.html',
})
export class FormNumberInput {
  label = input.required<string>();
  id = input.required<string>();
  field = input.required<FieldTree<number> | FieldTree<number | null>>();
  fieldState = input.required<FieldState<number, string> | FieldState<number | null, string>>();
  // Increment of the arrows : '1' for quantities, '0.01' for prices. Only a UI hint (FormRoot sets novalidate).
  step = input<string>('any');
}
