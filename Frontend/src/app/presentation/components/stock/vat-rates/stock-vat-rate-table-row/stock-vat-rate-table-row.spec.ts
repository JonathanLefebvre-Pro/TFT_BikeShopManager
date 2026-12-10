import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_VAT_RATE } from '@/app/testing/test-fixtures';
import { StockVatRateTableRow } from './stock-vat-rate-table-row';

describe('StockVatRateTableRow', () => {
  let component: StockVatRateTableRow;
  let fixture: ComponentFixture<StockVatRateTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockVatRateTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockVatRateTableRow);
    fixture.componentRef.setInput('vatRate', TEST_STOCK_VAT_RATE);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
