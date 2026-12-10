import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_BRAND } from '@/app/testing/test-fixtures';
import { StockBrandsTable } from './stock-brands-table';

describe('StockBrandsTable', () => {
  let component: StockBrandsTable;
  let fixture: ComponentFixture<StockBrandsTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBrandsTable],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBrandsTable);
    fixture.componentRef.setInput('brands', [TEST_STOCK_BRAND]);
    fixture.componentRef.setInput('currentPageNumber', 1);
    fixture.componentRef.setInput('maxPagesNumber', 1);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
