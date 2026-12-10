import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_LOCATION } from '@/app/testing/test-fixtures';
import { StockLocationTableRow } from './stock-location-table-row';

describe('StockLocationTableRow', () => {
  let component: StockLocationTableRow;
  let fixture: ComponentFixture<StockLocationTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockLocationTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockLocationTableRow);
    fixture.componentRef.setInput('location', TEST_STOCK_LOCATION);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
