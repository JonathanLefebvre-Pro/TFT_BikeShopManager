import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { CustomersEditPage } from './customers-edit-page';

describe('CustomersEditPage', () => {
  let component: CustomersEditPage;
  let fixture: ComponentFixture<CustomersEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomersEditPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomersEditPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
