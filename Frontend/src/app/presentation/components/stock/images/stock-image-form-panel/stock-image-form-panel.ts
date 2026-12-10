import { Component, computed, effect, input, output, signal, untracked } from '@angular/core';
import { apply, form, FormRoot } from '@angular/forms/signals';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { StockImage } from '@domain/Stock/stock-image';
import { AddStockImageFormData } from '@forms/models/stock/images/addStockImageFormData';
import { stockImageValidationSchema } from '@forms/validations/stock/stockImageValidationSchema';

// Owner of an image (SQL CK_Images_SingleOwner : exactly one of the two ids is set).
export interface StockImageOwner {
  articleId: number | null;
  bikeModelId: number | null;
}

// Presentational form used to add (image = null) or edit an image of an article / bike model.
// The owner is fixed by the gallery (not editable) ; emits the form data, the gallery calls the service.
@Component({
  imports: [FormTextInput, FormRoot],
  selector: 'app-stock-image-form-panel',
  styleUrl: './stock-image-form-panel.scss',
  templateUrl: './stock-image-form-panel.html',
})
export class StockImageFormPanel {
  public readonly owner = input.required<StockImageOwner>();
  // Image to edit, null to add a new one.
  public readonly image = input<StockImage | null>(null);

  public onSaveStockImageEvent = output<AddStockImageFormData>();
  public onCancelStockImageEvent = output();

  private readonly defaultErrorMessage: string = 'Something went wrong !';
  protected readonly errorMessage = signal<string>(this.defaultErrorMessage);
  protected readonly displayErrorMessage = signal<boolean>(false);

  protected readonly imageModel = signal<AddStockImageFormData>({
    articleId: null,
    bikeModelId: null,
    url: '',
    imageName: '',
  });

  protected readonly imageForm = form(
    this.imageModel,
    (schemaPath) => {
      apply(schemaPath, stockImageValidationSchema);
    },
    {
      submission: {
        action: async (model) => {
          this.displayErrorMessage.set(false);
          this.onSaveStockImageEvent.emit(model().value());
        },
      },
    },
  );

  protected readonly submitLabel = computed(() => (this.image() === null ? 'Add' : 'Save'));

  // Preview only for a valid http(s) url ; a link that does not answer shows a placeholder.
  protected readonly previewUrl = computed(() =>
    this.imageForm.url().valid() ? this.imageForm.url().value() : null,
  );
  protected readonly isPreviewBroken = signal<boolean>(false);

  constructor() {
    // (Re)initializes the model when the owner or the edited image changes.
    effect(() => {
      const owner = this.owner();
      const image = this.image();
      untracked(() =>
        this.imageForm().reset({
          articleId: owner.articleId,
          bikeModelId: owner.bikeModelId,
          url: image?.url ?? '',
          imageName: image?.imageName ?? '',
        }),
      );
    });
    // A new url gets a new chance to load.
    effect(() => {
      this.previewUrl();
      untracked(() => this.isPreviewBroken.set(false));
    });
  }

  protected handlePreviewError() {
    this.isPreviewBroken.set(true);
  }

  protected handleCancel(event: Event) {
    event.preventDefault();
    this.onCancelStockImageEvent.emit();
  }

  public handleDisplayErrorMessage(message: string = this.defaultErrorMessage) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }
}
