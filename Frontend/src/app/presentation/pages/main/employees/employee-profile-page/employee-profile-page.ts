import { UpdatePasswordDto } from '@/app/appCore/dtos/auth-user/updatePasswordDto';
import { Employee } from '@/app/domain/Employees/employee';
import { AuthUserService } from '@/app/infrastructure/services/auth-user/auth-user-service';
import { getErrorMessage, getSaveErrorMessage } from '@/app/infrastructure/utilities/api-error-utility';
import { EmployeeDtoMapper } from '@/app/presentation/mappers/employees/employee-dto-mapper';
import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { EmployeeProfileEditPanel } from '@components/employees/employee-profile-edit-panel/employee-profile-edit-panel';
import { EmployeeProfileSummary } from '@components/employees/employee-profile-summary/employee-profile-summary';

@Component({
  imports: [EmployeeProfileEditPanel, EmployeeProfileSummary],
  selector: 'app-employee-profile-page',
  styleUrl: './employee-profile-page.scss',
  templateUrl: './employee-profile-page.html',
})
export class EmployeeProfilePage implements OnInit {
  protected readonly authUserService = inject(AuthUserService);
  protected readonly employeeDtoMapper = inject(EmployeeDtoMapper);
  protected readonly destroyRef = inject(DestroyRef);

  protected readonly employee = signal<Employee | null>(null);
  protected readonly isLoading = signal<boolean>(true);
  protected readonly loadErrorMessage = signal<string | null>(null);

  protected readonly employeeProfileEditPanelChild = viewChild(EmployeeProfileEditPanel);

  public ngOnInit(): void {
    this.loadEmployee();
  }

  public handleUpdateProfilePassword(obj: { currentPassword: string; newPassword: string }) {
    const dto: UpdatePasswordDto = {
      OldPassword: obj.currentPassword,
      NewPassword: obj.newPassword,
    };

    this.authUserService
      .updateEmployeePassword(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.employeeProfileEditPanelChild()?.handleSubmitSuccess(),
        error: (err) => {
          console.error(err);
          this.employeeProfileEditPanelChild()?.handleDisplayErrorMessage(getSaveErrorMessage(err));
        },
      });
  }

  protected loadEmployee() {
    this.isLoading.set(true);
    this.loadErrorMessage.set(null);

    // Recover current authenticated employee
    this.authUserService
      .getEmployee()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.employee.set(this.employeeDtoMapper.ToEmployeeEntity(res));
          this.isLoading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.loadErrorMessage.set(getErrorMessage(err));
          this.isLoading.set(false);
        },
      });
  }
}
