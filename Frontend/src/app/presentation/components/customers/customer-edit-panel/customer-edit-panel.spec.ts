import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DatePipe } from '@angular/common';
import { TEST_CUSTOMER } from '@/app/testing/test-fixtures';
import { CustomerEditPanel } from './customer-edit-panel';

describe('CustomerEditPanel', () => {
  let component: CustomerEditPanel;
  let fixture: ComponentFixture<CustomerEditPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerEditPanel],
      providers: [DatePipe],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomerEditPanel);

    fixture.componentRef.setInput('customer', TEST_CUSTOMER);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
