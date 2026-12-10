import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_BRAND } from '@/app/testing/test-fixtures';
import { StockBrandTableRow } from './stock-brand-table-row';

describe('StockBrandTableRow', () => {
  let component: StockBrandTableRow;
  let fixture: ComponentFixture<StockBrandTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBrandTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBrandTableRow);
    fixture.componentRef.setInput('brand', TEST_STOCK_BRAND);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
