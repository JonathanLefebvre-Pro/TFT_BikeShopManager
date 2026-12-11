import { Component, ElementRef, input, signal, viewChild } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matClose, matMenu } from '@ng-icons/material-icons/baseline';

let nextId = 0;

// Navigation menu : the parent projects its links (<a>).
// Below the `nav` breakpoint (tablets and phones), the links are hidden behind a hamburger button and open as a
// vertical list ; from `nav` up, they are shown in a row and the button is hidden.
// `variant` : 'bar' = main navigation bar (dark), 'tabs' = tabs of a section page.
// The parent keeps the styles of its links.
@Component({
  imports: [NgIcon],
  selector: 'app-nav-menu',
  styleUrl: './nav-menu.scss',
  templateUrl: './nav-menu.html',
  providers: [provideIcons({ matMenu, matClose })],
  host: {
    '[class]': 'variant()',
    '[class.open]': 'isOpen()',
    '(keydown.escape)': 'handleEscape()',
  },
})
export class NavMenu {
  // Accessible name of the navigation, also shown next to the hamburger icon.
  public readonly label = input.required<string>();
  public readonly variant = input<'bar' | 'tabs'>('tabs');

  protected readonly isOpen = signal(false);
  protected readonly linksId = `nav-menu-links-${nextId++}`;

  private readonly toggleButton = viewChild.required<ElementRef<HTMLButtonElement>>('toggle');

  protected handleToggleMenu() {
    this.isOpen.update((open) => !open);
  }

  // A chosen link closes the menu.
  protected handleLinksClick(event: MouseEvent) {
    if ((event.target as HTMLElement).closest('a')) this.isOpen.set(false);
  }

  protected handleEscape() {
    if (!this.isOpen()) return;
    this.isOpen.set(false);
    this.toggleButton().nativeElement.focus();
  }
}
