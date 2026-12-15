import { ComponentFixture, TestBed } from '@angular/core/testing';
import {
  TEST_STOCK_BIKE_MODEL,
  TEST_STOCK_BIKE_UNIT,
  TEST_STOCK_BRAND,
  TEST_STOCK_LOCATION,
} from '@/app/testing/test-fixtures';
import { StockBikeUnitEditPanel } from './stock-bike-unit-edit-panel';

describe('StockBikeUnitEditPanel', () => {
  let component: StockBikeUnitEditPanel;
  let fixture: ComponentFixture<StockBikeUnitEditPanel>;

  const modelOptions = () =>
    [...(fixture.nativeElement.querySelectorAll('#BikeModel option') as NodeListOf<HTMLOptionElement>)].map((o) => o.text);

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeUnitEditPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeUnitEditPanel);
    fixture.componentRef.setInput('bikeUnit', TEST_STOCK_BIKE_UNIT);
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

  it('should keep the current model of the unit even if it is inactive', async () => {
    fixture.componentRef.setInput('bikeModels', [{ ...TEST_STOCK_BIKE_MODEL, isActive: false }]);
    await fixture.whenStable();
    expect(modelOptions()).toEqual(['-- Select a bike model --', 'Trek Domane SL 5 Gen 4 (inactive)']);
  });
});
