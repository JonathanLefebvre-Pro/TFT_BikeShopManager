import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { StockArticleAddDto } from '@appCore/dtos/stock/articles/stockArticleAddDto';
import { StockArticleAddPanel } from '@components/stock/articles/stock-article-add-panel/stock-article-add-panel';
import { StockArticleService } from '@infrastructure/services/stock/stock-article-service';
import { getEanAlreadyExistsMessage, getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockProductReferenceData, StockReferenceDataLoader } from '@pages/main/stock/stock-reference-data-loader';

@Component({
  imports: [StockArticleAddPanel],
  selector: 'app-stock-articles-add-page',
  styleUrl: './stock-articles-add-page.scss',
  templateUrl: './stock-articles-add-page.html',
})
export class StockArticlesAddPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly articleService = inject(StockArticleService);
  private readonly referenceDataLoader = inject(StockReferenceDataLoader);

  protected readonly articleAddPanel = viewChild(StockArticleAddPanel);
  // Brands, categories and VAT rates for the select lists (null while loading).
  protected readonly referenceData = signal<StockProductReferenceData | null>(null);
  protected readonly loadingError = signal<boolean>(false);

  public ngOnInit(): void {
    this.referenceDataLoader
      .loadProductReferenceData()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => this.referenceData.set(res),
        error: (error) => {
          console.error(error);
          this.loadingError.set(true);
        },
      });
  }

  protected handleAddStockArticle(dto: StockArticleAddDto) {
    this.articleService
      .add(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.articleAddPanel()?.handleFormReset();
          this.backToList();
        },
        error: (error) => {
          console.error(error);
          this.articleAddPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? getEanAlreadyExistsMessage('article', dto.ean)
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelAddStockArticle() {
    this.backToList();
  }

  private backToList() {
    this.routerService.navigate(['..'], { relativeTo: this.routeService });
  }
}
