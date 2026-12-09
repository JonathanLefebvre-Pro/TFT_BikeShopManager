import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DatePipe } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { CustomersAddPage } from './customers-add-page';

describe('CustomersAddPage', () => {
  let component: CustomersAddPage;
  let fixture: ComponentFixture<CustomersAddPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomersAddPage],
      providers: [DatePipe, provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomersAddPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
