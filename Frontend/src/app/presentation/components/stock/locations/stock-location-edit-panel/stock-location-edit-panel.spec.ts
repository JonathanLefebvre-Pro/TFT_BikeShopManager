import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_LOCATION } from '@/app/testing/test-fixtures';
import { StockLocationEditPanel } from './stock-location-edit-panel';

describe('StockLocationEditPanel', () => {
  let component: StockLocationEditPanel;
  let fixture: ComponentFixture<StockLocationEditPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockLocationEditPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockLocationEditPanel);
    fixture.componentRef.setInput('location', TEST_STOCK_LOCATION);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
