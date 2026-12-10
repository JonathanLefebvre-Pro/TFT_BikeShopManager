import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin } from 'rxjs';
import { StockArticleUpdateDto } from '@appCore/dtos/stock/articles/stockArticleUpdateDto';
import { StockArticleEditPanel } from '@components/stock/articles/stock-article-edit-panel/stock-article-edit-panel';
import { StockArticle } from '@domain/Stock/stock-article';
import { StockArticleService } from '@infrastructure/services/stock/stock-article-service';
import { getEanAlreadyExistsMessage, getSaveErrorMessage, isAlreadyExistsError } from '@infrastructure/utilities/api-error-utility';
import { StockArticleDtoMapper } from '@mappers/stock/articles/stock-article-dto-mapper';
import { StockProductReferenceData, StockReferenceDataLoader } from '@pages/main/stock/stock-reference-data-loader';

@Component({
  imports: [StockArticleEditPanel],
  selector: 'app-stock-articles-edit-page',
  styleUrl: './stock-articles-edit-page.scss',
  templateUrl: './stock-articles-edit-page.html',
})
export class StockArticlesEditPage implements OnInit {
  private readonly routerService = inject(Router);
  private readonly routeService = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly articleService = inject(StockArticleService);
  private readonly articleDtoMapper = inject(StockArticleDtoMapper);
  private readonly referenceDataLoader = inject(StockReferenceDataLoader);

  protected readonly articleEditPanel = viewChild(StockArticleEditPanel);
  protected readonly editedArticle = signal<StockArticle | null>(null);
  protected readonly referenceData = signal<StockProductReferenceData | null>(null);
  protected readonly loadingError = signal<boolean>(false);

  public ngOnInit(): void {
    this.routeService.params.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      const id = Number(params['id']);
      if (!Number.isInteger(id) || id <= 0) {
        this.loadingError.set(true);
        return;
      }

      forkJoin({
        article: this.articleService.getById(id),
        referenceData: this.referenceDataLoader.loadProductReferenceData(),
      })
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (res) => {
            this.referenceData.set(res.referenceData);
            this.editedArticle.set(this.articleDtoMapper.ToStockArticleEntity(res.article));
          },
          error: (error) => {
            console.error(error);
            this.loadingError.set(true);
          },
        });
    });
  }

  protected handleUpdateStockArticle(event: { id: number; obj: StockArticleUpdateDto }) {
    this.articleService
      .update(event.id, event.obj)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.exitEdit(),
        error: (error) => {
          console.error(error);
          this.articleEditPanel()?.handleDisplayErrorMessage(
            isAlreadyExistsError(error)
              ? getEanAlreadyExistsMessage('article', event.obj.ean)
              : getSaveErrorMessage(error),
          );
        },
      });
  }

  protected handleCancelUpdateStockArticle() {
    this.exitEdit();
  }

  private exitEdit() {
    this.articleEditPanel()?.handleFormReset();
    this.editedArticle.set(null);
    this.routerService.navigate(['../..'], { relativeTo: this.routeService });
  }
}
