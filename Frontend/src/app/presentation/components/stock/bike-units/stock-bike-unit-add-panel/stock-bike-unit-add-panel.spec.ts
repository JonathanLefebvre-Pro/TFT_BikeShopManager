import { ComponentFixture, TestBed } from '@angular/core/testing';
import {
  TEST_STOCK_BIKE_MODEL,
  TEST_STOCK_BRAND,
  TEST_STOCK_LOCATION,
} from '@/app/testing/test-fixtures';
import { StockBikeUnitAddPanel } from './stock-bike-unit-add-panel';

describe('StockBikeUnitAddPanel', () => {
  let component: StockBikeUnitAddPanel;
  let fixture: ComponentFixture<StockBikeUnitAddPanel>;

  const modelOptions = () =>
    [...(fixture.nativeElement.querySelectorAll('#BikeModel option') as NodeListOf<HTMLOptionElement>)].map((o) => o.text);

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeUnitAddPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeUnitAddPanel);
    fixture.componentRef.setInput('bikeModels', [
      TEST_STOCK_BIKE_MODEL,
      { ...TEST_STOCK_BIKE_MODEL, id: 2, name: 'Marlin', model: '7', isActive: false },
    ]);
    fixture.componentRef.setInput('brands', [TEST_STOCK_BRAND]);
    fixture.componentRef.setInput('locations', [TEST_STOCK_LOCATION]);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should only offer the active bike models', () => {
    expect(modelOptions()).toEqual(['-- Select a bike model --', 'Trek Domane SL 5 Gen 4']);
  });
});
