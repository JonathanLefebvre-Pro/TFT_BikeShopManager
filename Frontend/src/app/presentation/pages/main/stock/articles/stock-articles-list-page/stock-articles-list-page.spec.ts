import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockArticlesListPage } from './stock-articles-list-page';

describe('StockArticlesListPage', () => {
  let component: StockArticlesListPage;
  let fixture: ComponentFixture<StockArticlesListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockArticlesListPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockArticlesListPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
