import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_CATEGORY } from '@/app/testing/test-fixtures';
import { StockCategoryEditPanel } from './stock-category-edit-panel';

describe('StockCategoryEditPanel', () => {
  let component: StockCategoryEditPanel;
  let fixture: ComponentFixture<StockCategoryEditPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockCategoryEditPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockCategoryEditPanel);
    fixture.componentRef.setInput('category', TEST_STOCK_CATEGORY);
    fixture.componentRef.setInput('categories', [TEST_STOCK_CATEGORY]);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
