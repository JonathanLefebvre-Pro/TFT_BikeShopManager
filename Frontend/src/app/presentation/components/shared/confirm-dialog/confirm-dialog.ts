import { Component, effect, ElementRef, input, output, viewChild } from '@angular/core';

// Modal confirmation dialog built on the native <dialog> element
// (backdrop, focus trap and Escape key handled by the browser).
// The parent controls it through [isOpen] and closes it on either output.
@Component({
  imports: [],
  selector: 'app-confirm-dialog',
  styleUrl: './confirm-dialog.scss',
  templateUrl: './confirm-dialog.html',
})
export class ConfirmDialog {
  public readonly isOpen = input.required<boolean>();
  public readonly title = input<string>('Confirmation');
  public readonly message = input.required<string>();
  public readonly confirmLabel = input<string>('Confirm');
  public readonly cancelLabel = input<string>('Cancel');
  public readonly danger = input<boolean>(false);

  public onConfirmEvent = output();
  public onCancelEvent = output();

  private readonly dialogElement = viewChild.required<ElementRef<HTMLDialogElement>>('dialog');

  constructor() {
    effect(() => {
      const dialog = this.dialogElement().nativeElement;
      if (this.isOpen() && !dialog.open) dialog.showModal?.();
      else if (!this.isOpen() && dialog.open) dialog.close();
    });
  }

  protected handleConfirm() {
    this.onConfirmEvent.emit();
  }

  protected handleCancel() {
    this.onCancelEvent.emit();
  }

  // Escape key : let the parent close the dialog through [isOpen].
  protected handleNativeCancel(event: Event) {
    event.preventDefault();
    this.handleCancel();
  }

  // A click on the backdrop targets the <dialog> itself, not its content.
  protected handleBackdropClick(event: MouseEvent) {
    if (event.target === this.dialogElement().nativeElement) this.handleCancel();
  }
}
