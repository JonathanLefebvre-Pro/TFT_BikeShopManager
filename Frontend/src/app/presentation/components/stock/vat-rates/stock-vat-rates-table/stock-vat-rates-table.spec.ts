import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_VAT_RATE } from '@/app/testing/test-fixtures';
import { StockVatRatesTable } from './stock-vat-rates-table';

describe('StockVatRatesTable', () => {
  let component: StockVatRatesTable;
  let fixture: ComponentFixture<StockVatRatesTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockVatRatesTable],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockVatRatesTable);
    fixture.componentRef.setInput('vatRates', [TEST_STOCK_VAT_RATE]);
    fixture.componentRef.setInput('currentPageNumber', 1);
    fixture.componentRef.setInput('maxPagesNumber', 1);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
