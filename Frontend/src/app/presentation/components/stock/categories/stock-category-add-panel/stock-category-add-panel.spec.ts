import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_CATEGORY } from '@/app/testing/test-fixtures';
import { StockCategoryAddPanel } from './stock-category-add-panel';

describe('StockCategoryAddPanel', () => {
  let component: StockCategoryAddPanel;
  let fixture: ComponentFixture<StockCategoryAddPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockCategoryAddPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockCategoryAddPanel);
    fixture.componentRef.setInput('categories', [TEST_STOCK_CATEGORY]);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
