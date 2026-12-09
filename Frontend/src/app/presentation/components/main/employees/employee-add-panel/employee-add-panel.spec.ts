import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DatePipe } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { EmployeeAddPanel } from './employee-add-panel';

describe('EmployeeAddPanel', () => {
  let component: EmployeeAddPanel;
  let fixture: ComponentFixture<EmployeeAddPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeeAddPanel],
      providers: [DatePipe, provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeeAddPanel);

    fixture.componentRef.setInput('roleSelectOptions', []);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
