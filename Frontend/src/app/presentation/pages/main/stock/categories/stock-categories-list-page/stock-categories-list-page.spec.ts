import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockCategoriesListPage } from './stock-categories-list-page';

describe('StockCategoriesListPage', () => {
  let component: StockCategoriesListPage;
  let fixture: ComponentFixture<StockCategoriesListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockCategoriesListPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockCategoriesListPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
