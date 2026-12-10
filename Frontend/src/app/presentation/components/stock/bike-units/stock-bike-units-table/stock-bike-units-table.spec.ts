import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_BIKE_UNIT } from '@/app/testing/test-fixtures';
import { StockBikeUnitsTable } from './stock-bike-units-table';

describe('StockBikeUnitsTable', () => {
  let component: StockBikeUnitsTable;
  let fixture: ComponentFixture<StockBikeUnitsTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeUnitsTable],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeUnitsTable);
    fixture.componentRef.setInput('bikeUnits', [TEST_STOCK_BIKE_UNIT]);
    fixture.componentRef.setInput('currentPageNumber', 1);
    fixture.componentRef.setInput('maxPagesNumber', 1);
    fixture.componentRef.setInput('bikeModelLabels', new Map());
    fixture.componentRef.setInput('bikeModelBrandNames', new Map());
    fixture.componentRef.setInput('locationNames', new Map());
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
