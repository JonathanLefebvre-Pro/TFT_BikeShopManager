import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DatePipe } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { CustomerAddPanel } from './customer-add-panel';

describe('AddCustomer', () => {
  let component: CustomerAddPanel;
  let fixture: ComponentFixture<CustomerAddPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerAddPanel],
      providers: [DatePipe, provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomerAddPanel);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
