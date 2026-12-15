import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_LOCATION } from '@/app/testing/test-fixtures';
import { StockLocationsTable } from './stock-locations-table';

describe('StockLocationsTable', () => {
  let component: StockLocationsTable;
  let fixture: ComponentFixture<StockLocationsTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockLocationsTable],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockLocationsTable);
    fixture.componentRef.setInput('locations', [TEST_STOCK_LOCATION]);
    fixture.componentRef.setInput('currentPageNumber', 1);
    fixture.componentRef.setInput('maxPagesNumber', 1);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
