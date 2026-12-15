import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_BRAND } from '@/app/testing/test-fixtures';
import { StockBrandEditPanel } from './stock-brand-edit-panel';

describe('StockBrandEditPanel', () => {
  let component: StockBrandEditPanel;
  let fixture: ComponentFixture<StockBrandEditPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBrandEditPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBrandEditPanel);
    fixture.componentRef.setInput('brand', TEST_STOCK_BRAND);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
