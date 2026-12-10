import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin, Observable } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ConfirmDialog } from '@components/shared/confirm-dialog/confirm-dialog';
import { SearchInput } from '@components/shared/search-input/search-input';
import { StockArticlesTable } from '@components/stock/articles/stock-articles-table/stock-articles-table';
import { StockArticle } from '@domain/Stock/stock-article';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockArticleService } from '@infrastructure/services/stock/stock-article-service';
import { getDeleteErrorMessage, getErrorMessage } from '@infrastructure/utilities/api-error-utility';
import { getStockCategoryPath } from '@infrastructure/utilities/stock-category-utility';
import { StockArticleDtoMapper } from '@mappers/stock/articles/stock-article-dto-mapper';
import { StockProductReferenceData, StockReferenceDataLoader } from '@pages/main/stock/stock-reference-data-loader';
import { StockDisplaySettings } from '@pages/main/stock/stock-display-settings';
import { StockImage } from '@domain/Stock/stock-image';
import { StockImageService } from '@infrastructure/services/stock/stock-image-service';
import { StockImageDtoMapper } from '@mappers/stock/images/stock-image-dto-mapper';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { matVisibility, matVisibilityOff } from '@ng-icons/material-icons/baseline';

// The API returns the whole list (no pagination, no keywords) :
// search and pagination are done client-side (server pagination planned later).
import { StockPermissions } from '@infrastructure/services/stock/stock-permissions-service';

@Component({
  imports: [StockArticlesTable, SearchInput, ConfirmDialog, RouterLink, NgIcon],
  selector: 'app-stock-articles-list-page',
  styleUrl: './stock-articles-list-page.scss',
  templateUrl: './stock-articles-list-page.html',
  providers: [provideIcons({ matVisibility, matVisibilityOff })],
})
export class StockArticlesListPage implements OnInit {
  // Buttons shown according to the role of the connected user.
  protected readonly permissions = inject(StockPermissions);
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly articleService = inject(StockArticleService);
  private readonly articleDtoMapper = inject(StockArticleDtoMapper);
  private readonly referenceDataLoader = inject(StockReferenceDataLoader);
  protected readonly displaySettings = inject(StockDisplaySettings);

  private readonly imageService = inject(StockImageService);
  private readonly imageDtoMapper = inject(StockImageDtoMapper);

  protected readonly pageSize: number = 10;

  private readonly articles = signal<StockArticle[]>([]);
  // All the images (API : no filter by owner), grouped per product for the details of the rows.
  private readonly images = signal<StockImage[]>([]);
  protected readonly imagesByArticle = computed<ReadonlyMap<number, StockImage[]>>(() => {
    const images = new Map<number, StockImage[]>();
    for (const image of this.images()) {
      if (image.articleId === null) continue;
      images.set(image.articleId, [...(images.get(image.articleId) ?? []), image]);
    }
    return images;
  });
  private readonly referenceData = signal<StockProductReferenceData>({ brands: [], categories: [], vatRates: [] });
  protected readonly keywords = signal<string>('');
  protected readonly pageNumber = signal<number>(1);
  protected readonly displayErrorMessage = signal<boolean>(false);
  protected readonly errorMessage = signal<string>('');
  // Article waiting for confirmation in the delete dialog (null = dialog closed).
  protected readonly articleToDelete = signal<StockArticle | null>(null);
  protected readonly deleteMessage = computed(
    () => `Do you really want to delete the article "${this.articleToDelete()?.name ?? ''}" ? This cannot be undone.`,
  );

  // id => label, the API only returns the ids.
  protected readonly brandNames = computed<ReadonlyMap<number, string>>(
    () => new Map(this.referenceData().brands.map((b) => [b.id, b.name])),
  );
  protected readonly categoryPaths = computed<ReadonlyMap<number, string>>(() => {
    const categories = this.referenceData().categories;
    return new Map(categories.map((c) => [c.id, getStockCategoryPath(c, categories)]));
  });
  protected readonly vatRates = computed<ReadonlyMap<number, StockVatRate>>(
    () => new Map(this.referenceData().vatRates.map((v) => [v.id, v])),
  );

  // Search on the name or the EAN.
  private readonly filteredArticles = computed(() => {
    const keywords = this.keywords().toLowerCase();
    return keywords === ''
      ? this.articles()
      : this.articles().filter(
          (a) => a.name.toLowerCase().includes(keywords) || (a.ean ?? '').includes(keywords),
        );
  });
  protected readonly totalPages = computed(() =>
    Math.ceil(this.filteredArticles().length / this.pageSize),
  );
  protected readonly pagedArticles = computed(() => {
    const start = (this.pageNumber() - 1) * this.pageSize;
    return this.filteredArticles().slice(start, start + this.pageSize);
  });

  public ngOnInit(): void {
    this.displayErrorMessage.set(false);
    forkJoin({
      articles: this.articleService.get(),
      images: this.imageService.get(),
      referenceData: this.referenceDataLoader.loadProductReferenceData(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.referenceData.set(res.referenceData);
          this.images.set(this.imageDtoMapper.ToStockImageEntities(res.images));
          this.articles.set(this.articleDtoMapper.ToStockArticleEntities(res.articles));
        },
        error: (error) => {
          console.error(error);
          this.showError(getErrorMessage(error));
        },
      });
  }

  protected handleSearchStockArticles(keywords: string) {
    this.keywords.set(keywords);
    this.pageNumber.set(1);
  }
  protected handleClearSearchStockArticles() {
    this.handleSearchStockArticles('');
  }

  protected handleNextPage() {
    if (this.pageNumber() < this.totalPages()) this.pageNumber.update((n) => n + 1);
  }
  protected handlePreviousPage() {
    if (this.pageNumber() > 1) this.pageNumber.update((n) => n - 1);
  }

  protected handleEditStockArticle(id: number) {
    this.routerService.navigate(['edit', id], { relativeTo: this.routeService });
  }

  protected handleEnableStockArticle(id: number) {
    this.runThenReload(this.articleService.enable(id));
  }
  protected handleDisableStockArticle(id: number) {
    this.runThenReload(this.articleService.disable(id));
  }

  protected handleDeleteStockArticle(article: StockArticle) {
    this.articleToDelete.set(article);
  }
  protected handleCancelDeleteStockArticle() {
    this.articleToDelete.set(null);
  }
  protected handleConfirmDeleteStockArticle() {
    const article = this.articleToDelete();
    this.articleToDelete.set(null);
    if (article === null) return;

    this.runThenReload(this.articleService.delete(article.id), (error) =>
      getDeleteErrorMessage(error, article.name),
    );
  }

  // An image was added, updated or deleted in the details of a row.
  protected handleStockImagesChanged() {
    this.displayErrorMessage.set(false);
    this.imageService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => this.images.set(this.imageDtoMapper.ToStockImageEntities(res)),
        error: (error) => {
          console.error(error);
          this.showError(getErrorMessage(error));
        },
      });
  }

  private runThenReload(
    request: Observable<HttpResponse<boolean>>,
    errorMessage: (error: unknown) => string = getErrorMessage,
  ) {
    this.displayErrorMessage.set(false);
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.getArticles(),
      error: (error) => {
        console.error(error);
        this.showError(errorMessage(error));
      },
    });
  }

  private getArticles() {
    this.articleService
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.articles.set(this.articleDtoMapper.ToStockArticleEntities(res));
          // Stay on a valid page after a delete.
          if (this.pageNumber() > Math.max(this.totalPages(), 1))
            this.pageNumber.set(Math.max(this.totalPages(), 1));
        },
        error: (error) => {
          console.error(error);
          this.articles.set([]);
          this.showError(getErrorMessage(error));
        },
      });
  }

  private showError(message: string) {
    this.errorMessage.set(message);
    this.displayErrorMessage.set(true);
  }
}
