import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockCategoriesEditPage } from './stock-categories-edit-page';

describe('StockCategoriesEditPage', () => {
  let component: StockCategoriesEditPage;
  let fixture: ComponentFixture<StockCategoriesEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockCategoriesEditPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockCategoriesEditPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
