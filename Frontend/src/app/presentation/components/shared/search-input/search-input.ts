import { Component, input, model, output } from '@angular/core';

// Generic search field (text + Search / Clear), reusable by every list page.
@Component({
  imports: [],
  selector: 'app-search-input',
  styleUrl: './search-input.scss',
  templateUrl: './search-input.html',
})
export class SearchInput {
  public readonly placeholder = input<string>('Search...');

  public onSearchEvent = output<string>();
  public onClearSearchEvent = output();

  protected inputValue = model<string>('');

  protected handleSubmit(event: Event) {
    event.preventDefault();
    this.onSearchEvent.emit(this.inputValue().trim());
  }

  protected handleClear() {
    if (this.inputValue() === '') return;

    this.inputValue.set('');
    this.onClearSearchEvent.emit();
  }
}
