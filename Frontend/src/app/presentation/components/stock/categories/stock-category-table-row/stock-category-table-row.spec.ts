import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_CATEGORY } from '@/app/testing/test-fixtures';
import { StockCategoryTableRow } from './stock-category-table-row';

describe('StockCategoryTableRow', () => {
  let component: StockCategoryTableRow;
  let fixture: ComponentFixture<StockCategoryTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockCategoryTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockCategoryTableRow);
    fixture.componentRef.setInput('category', TEST_STOCK_CATEGORY);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  const deleteButton = () => fixture.nativeElement.querySelector('button.delete') as HTMLButtonElement;

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should enable delete for a category without sub-categories', () => {
    expect(deleteButton().disabled).toBe(false);
  });

  it('should disable delete for a parent category', async () => {
    fixture.componentRef.setInput('childrenCount', 2);
    await fixture.whenStable();
    expect(deleteButton().disabled).toBe(true);
    expect(deleteButton().title).toBe('Delete or move its 2 sub-categories first');
  });
});
