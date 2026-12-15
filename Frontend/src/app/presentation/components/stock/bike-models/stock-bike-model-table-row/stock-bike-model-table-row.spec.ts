import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_BIKE_MODEL, TEST_STOCK_IMAGE } from '@/app/testing/test-fixtures';
import { StockBikeModelTableRow } from './stock-bike-model-table-row';

describe('StockBikeModelTableRow', () => {
  let component: StockBikeModelTableRow;
  let fixture: ComponentFixture<StockBikeModelTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeModelTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeModelTableRow);
    fixture.componentRef.setInput('bikeModel', TEST_STOCK_BIKE_MODEL);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  const purchaseCells = () => fixture.nativeElement.querySelectorAll('td.purchase') as NodeListOf<HTMLElement>;
  const deleteButton = () => fixture.nativeElement.querySelector('button.delete') as HTMLButtonElement;

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display the purchase price and the VAT rate by default', () => {
    expect(purchaseCells().length).toBe(2);
    expect(purchaseCells()[0].textContent).toContain('€1,800.00');
  });

  it('should hide the purchase price and the VAT rate', async () => {
    fixture.componentRef.setInput('showPurchasePrices', false);
    await fixture.whenStable();
    expect(purchaseCells().length).toBe(0);
  });

  it('should enable delete for a model without bike units', () => {
    expect(deleteButton().disabled).toBe(false);
  });

  it('should disable delete for a model with bike units', async () => {
    fixture.componentRef.setInput('unitsCount', 3);
    await fixture.whenStable();
    expect(deleteButton().disabled).toBe(true);
    expect(deleteButton().title).toBe('Delete its 3 bike units first');
  });

  it('should disable delete while it has images', async () => {
    const button = () => fixture.nativeElement.querySelector('button.delete') as HTMLButtonElement;
    fixture.componentRef.setInput('images', [TEST_STOCK_IMAGE, { ...TEST_STOCK_IMAGE, id: 2 }]);
    await fixture.whenStable();
    expect(button().disabled).toBe(true);
    expect(button().title).toBe('Delete its 2 images first');
  });

  const statusBadge = () => fixture.nativeElement.querySelector('td .status') as HTMLElement;

  it('should display an "Active" badge for an active bike model', () => {
    expect(statusBadge().dataset['status']).toBe('active');
    expect(statusBadge().textContent?.trim()).toBe('Active');
  });

  it('should display an "Inactive" badge for an inactive bike model', async () => {
    fixture.componentRef.setInput('bikeModel', { ...TEST_STOCK_BIKE_MODEL, isActive: false });
    await fixture.whenStable();
    expect(statusBadge().dataset['status']).toBe('inactive');
    expect(statusBadge().textContent?.trim()).toBe('Inactive');
  });
});
