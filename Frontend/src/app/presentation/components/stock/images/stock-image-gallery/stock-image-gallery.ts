import { Component, computed, DestroyRef, inject, input, output, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';
import { ConfirmDialog } from '@components/shared/confirm-dialog/confirm-dialog';
import {
  StockImageFormPanel,
  StockImageOwner,
} from '@components/stock/images/stock-image-form-panel/stock-image-form-panel';
import { StockImage } from '@domain/Stock/stock-image';
import { AddStockImageFormData } from '@forms/models/stock/images/addStockImageFormData';
import { StockImageService } from '@infrastructure/services/stock/stock-image-service';
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';
import { getErrorMessage, getSaveErrorMessage } from '@infrastructure/utilities/api-error-utility';
import { StockImageFormDtoMapper } from '@mappers/stock/images/stock-image-form-dto-mapper';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matDelete, matEdit } from '@ng-icons/material-icons/baseline';

// Images of ONE article or bike model, shown in the details of its table row (links to external images only).
// Unlike the other stock panels, it calls the service itself : it is nested in a row, so errors are displayed
// here, next to the images. After a successful add / update / delete, the list page reloads the images
// (onStockImagesChangedEvent, relayed by the row and the table).
// No unique key in SQL (Stock.Images) : no "already exists" error.
@Component({
  imports: [StockImageFormPanel, ConfirmDialog, NgIcon],
  selector: 'app-stock-image-gallery',
  styleUrl: './stock-image-gallery.scss',
  templateUrl: './stock-image-gallery.html',
  providers: [provideIcons({ matEdit, matDelete })],
})
export class StockImageGallery {
  protected readonly permissions = inject(StockPermissions);
  private readonly destroyRef = inject(DestroyRef);
  private readonly imageService = inject(StockImageService);
  private readonly formDtoMapper = inject(StockImageFormDtoMapper);

  public readonly images = input.required<StockImage[]>();
  public readonly owner = input.required<StockImageOwner>();

  public onStockImagesChangedEvent = output();

  private readonly formPanel = viewChild(StockImageFormPanel);

  // Form closed, add form, or edit form of an image.
  protected readonly formMode = signal<'closed' | 'add' | 'edit'>('closed');
  protected readonly imageToEdit = signal<StockImage | null>(null);
  // Image waiting for confirmation in the delete dialog (null = dialog closed).
  protected readonly imageToDelete = signal<StockImage | null>(null);
  protected readonly deleteMessage = computed(
    () => `Do you really want to delete the image "${this.imageToDelete()?.imageName ?? ''}" ? This cannot be undone.`,
  );
  // Urls that did not load (external link broken) : a placeholder is shown instead.
  protected readonly brokenUrls = signal<ReadonlySet<string>>(new Set());

  protected readonly displayErrorMessage = signal<boolean>(false);
  protected readonly errorMessage = signal<string>('');

  protected handleImageError(url: string) {
    this.brokenUrls.update((urls) => new Set(urls).add(url));
  }

  protected handleOpenAddForm() {
    this.displayErrorMessage.set(false);
    this.imageToEdit.set(null);
    this.formMode.set('add');
  }

  protected handleEditStockImage(image: StockImage) {
    this.displayErrorMessage.set(false);
    this.imageToEdit.set(image);
    this.formMode.set('edit');
  }

  protected handleCancelStockImageForm() {
    this.closeForm();
  }

  protected handleSaveStockImage(formData: AddStockImageFormData) {
    const image = this.imageToEdit();
    const request: Observable<unknown> =
      image === null
        ? this.imageService.add(this.formDtoMapper.ToStockImageAddDto(formData))
        : this.imageService.update(image.id, this.formDtoMapper.ToStockImageUpdateDto(formData));

    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.closeForm();
        this.onStockImagesChangedEvent.emit();
      },
      error: (error) => {
        console.error(error);
        this.formPanel()?.handleDisplayErrorMessage(getSaveErrorMessage(error));
      },
    });
  }

  protected handleDeleteStockImage(image: StockImage) {
    this.imageToDelete.set(image);
  }
  protected handleCancelDeleteStockImage() {
    this.imageToDelete.set(null);
  }
  protected handleConfirmDeleteStockImage() {
    const image = this.imageToDelete();
    this.imageToDelete.set(null);
    if (image === null) return;

    this.displayErrorMessage.set(false);
    this.imageService
      .delete(image.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          // The deleted image may be the one being edited.
          if (this.imageToEdit()?.id === image.id) this.closeForm();
          this.onStockImagesChangedEvent.emit();
        },
        error: (error) => {
          console.error(error);
          this.errorMessage.set(getErrorMessage(error));
          this.displayErrorMessage.set(true);
        },
      });
  }

  private closeForm() {
    this.formMode.set('closed');
    this.imageToEdit.set(null);
  }
}
