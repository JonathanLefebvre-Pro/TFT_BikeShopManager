import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_CUSTOMER } from '@/app/testing/test-fixtures';
import { CustomerTableRow } from './customer-table-row';

describe('CustomerTableRow', () => {
  let component: CustomerTableRow;
  let fixture: ComponentFixture<CustomerTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerTableRow],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomerTableRow);
    fixture.componentRef.setInput('customer', TEST_CUSTOMER);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
