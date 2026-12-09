import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CustomersTable } from './customers-table';

describe('CustomersTable', () => {
  let component: CustomersTable;
  let fixture: ComponentFixture<CustomersTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomersTable],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomersTable);
    fixture.componentRef.setInput('customers', []);
    fixture.componentRef.setInput('currentPageNumber', 1);
    fixture.componentRef.setInput('maxPagesNumber', 1);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
