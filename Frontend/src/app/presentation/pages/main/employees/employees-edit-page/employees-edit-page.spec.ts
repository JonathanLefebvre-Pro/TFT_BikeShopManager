import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { EmployeesEditPage } from './employees-edit-page';

describe('EmployeesEditPage', () => {
  let component: EmployeesEditPage;
  let fixture: ComponentFixture<EmployeesEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeesEditPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeesEditPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
