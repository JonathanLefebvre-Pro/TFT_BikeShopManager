import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DatePipe } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { EmployeesAddPage } from './employees-add-page';

describe('EmployeesAddPage', () => {
  let component: EmployeesAddPage;
  let fixture: ComponentFixture<EmployeesAddPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeesAddPage],
      providers: [DatePipe, provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeesAddPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
