import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockArticlesAddPage } from './stock-articles-add-page';

describe('StockArticlesAddPage', () => {
  let component: StockArticlesAddPage;
  let fixture: ComponentFixture<StockArticlesAddPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockArticlesAddPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockArticlesAddPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
