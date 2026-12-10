import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_BIKE_MODEL } from '@/app/testing/test-fixtures';
import { StockBikeModelsTable } from './stock-bike-models-table';

describe('StockBikeModelsTable', () => {
  let component: StockBikeModelsTable;
  let fixture: ComponentFixture<StockBikeModelsTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeModelsTable],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeModelsTable);
    fixture.componentRef.setInput('bikeModels', [TEST_STOCK_BIKE_MODEL]);
    fixture.componentRef.setInput('currentPageNumber', 1);
    fixture.componentRef.setInput('maxPagesNumber', 1);
    fixture.componentRef.setInput('brandNames', new Map());
    fixture.componentRef.setInput('categoryPaths', new Map());
    fixture.componentRef.setInput('vatRates', new Map());
    fixture.componentRef.setInput('unitsCounts', new Map());
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
