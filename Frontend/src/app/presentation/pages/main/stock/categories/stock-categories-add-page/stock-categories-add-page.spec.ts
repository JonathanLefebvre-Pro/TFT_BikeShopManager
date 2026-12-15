import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockCategoriesAddPage } from './stock-categories-add-page';

describe('StockCategoriesAddPage', () => {
  let component: StockCategoriesAddPage;
  let fixture: ComponentFixture<StockCategoriesAddPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockCategoriesAddPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockCategoriesAddPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
