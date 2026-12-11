import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EmployeeProfileEditPanel } from './employee-profile-edit-panel';

describe('EmployeeProfileEditPanel', () => {
  let component: EmployeeProfileEditPanel;
  let fixture: ComponentFixture<EmployeeProfileEditPanel>;
  let element: HTMLElement;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeeProfileEditPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeeProfileEditPanel);
    component = fixture.componentInstance;
    element = fixture.nativeElement;
    await fixture.whenStable();
  });

  it('should create with the submit button disabled', () => {
    expect(component).toBeTruthy();
    const submit = element.querySelector<HTMLInputElement>('input[type="submit"]');
    expect(submit?.disabled).toBe(true);
  });

  it('should display the success message', async () => {
    component.handleSubmitSuccess();
    await fixture.whenStable();
    expect(element.querySelector('.success-message')).not.toBeNull();
    expect(element.querySelector('.error-message')).toBeNull();
  });

  it('should display the given error message', async () => {
    component.handleDisplayErrorMessage('Wrong password !');
    await fixture.whenStable();
    expect(element.querySelector('.error-message')?.textContent?.trim()).toBe('Wrong password !');
  });
});
