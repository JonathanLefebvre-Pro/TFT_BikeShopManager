import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { StockPage } from './stock-page';

describe('StockPage', () => {
  let component: StockPage;
  let fixture: ComponentFixture<StockPage>;
  const createAs = async (userRole: UserRoles) => {
    await TestBed.configureTestingModule({
      imports: [StockPage],
      providers: [provideRouter([]), provideTestAuthRole(userRole)],
    }).compileComponents();
    fixture = TestBed.createComponent(StockPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  };

  const menuLabels = () =>
    [...(fixture.nativeElement.querySelectorAll('nav a') as NodeListOf<HTMLAnchorElement>)].map((a) => a.textContent?.trim());

  it('should create', async () => {
    await createAs(UserRoles.Admin);
    expect(component).toBeTruthy();
  });

  it('should show the whole menu to a seller', async () => {
    await createAs(UserRoles.Seller);
    expect(menuLabels()).toEqual(['Articles', 'Bike models', 'Bike units', 'Brands', 'Categories', 'Locations', 'VAT rates']);
  });

  it('should hide the reference data to a mechanic', async () => {
    await createAs(UserRoles.Mechanic);
    expect(menuLabels()).toEqual(['Articles', 'Bike models', 'Bike units']);
  });
});
