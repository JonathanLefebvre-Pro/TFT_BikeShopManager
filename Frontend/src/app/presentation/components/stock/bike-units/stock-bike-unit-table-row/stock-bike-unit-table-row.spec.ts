import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_BIKE_UNIT } from '@/app/testing/test-fixtures';
import { StockBikeUnitTableRow } from './stock-bike-unit-table-row';

describe('StockBikeUnitTableRow', () => {
  let component: StockBikeUnitTableRow;
  let fixture: ComponentFixture<StockBikeUnitTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeUnitTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeUnitTableRow);
    fixture.componentRef.setInput('bikeUnit', TEST_STOCK_BIKE_UNIT);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  const editButton = () => fixture.nativeElement.querySelector('button.edit') as HTMLButtonElement;
  const deleteButton = () => fixture.nativeElement.querySelector('button.delete') as HTMLButtonElement;

  it('should enable edit and delete for a unit in stock', () => {
    expect(editButton().disabled).toBe(false);
    expect(deleteButton().disabled).toBe(false);
  });

  it('should disable delete for a sold unit', async () => {
    fixture.componentRef.setInput('bikeUnit', { ...TEST_STOCK_BIKE_UNIT, status: 'Sold' });
    await fixture.whenStable();
    expect(deleteButton().disabled).toBe(true);
    expect(deleteButton().title).toBe('A sold bike unit cannot be deleted');
  });

  it('should disable delete but keep edit for a reserved unit', async () => {
    fixture.componentRef.setInput('bikeUnit', { ...TEST_STOCK_BIKE_UNIT, status: 'Reserved' });
    await fixture.whenStable();
    expect(deleteButton().disabled).toBe(true);
    expect(deleteButton().title).toBe('Set the status back to In stock before deleting');
    expect(editButton().disabled).toBe(false);
  });

  it('should disable edit for a sold unit', async () => {
    fixture.componentRef.setInput('bikeUnit', { ...TEST_STOCK_BIKE_UNIT, status: 'Sold' });
    await fixture.whenStable();
    expect(editButton().disabled).toBe(true);
    expect(editButton().title).toBe('A sold bike unit cannot be edited');
  });

  it('should display a readable status', () => {
    expect(fixture.nativeElement.querySelector('.status').textContent.trim()).toBe('In stock');
  });
});
