import { getAlreadyExistsMessage, getSaveErrorMessage } from '@infrastructure/utilities/api-error-utility';
import { SelectOption } from '@forms/models/shared/selectOption';
import { Component, computed, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { EmployeeEditPanel } from '@components/employees/employee-edit-panel/employee-edit-panel';
import { ActivatedRoute, Router } from '@angular/router';
import { EmployeeService } from '@/app/infrastructure/services/employees/employee-service';
import { EmployeeDtoMapper } from '@/app/presentation/mappers/employees/employee-dto-mapper';
import { Employee } from '@/app/domain/Employees/employee';
import { EmployeeUpdateDto } from '@/app/appCore/dtos/employees/employeeUpdateDto';
import { IRoleRepository } from '@/app/appCore/abstraction/repositories/roles/irole-repository';
import { RoleService } from '@/app/infrastructure/services/roles/role-service';
import { Role } from '@/app/domain/Roles/role';
import { RoleDtoMapper } from '@/app/presentation/mappers/roles/role-dto-mapper';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  imports: [EmployeeEditPanel],
  selector: 'app-employees-edit-page',
  styleUrl: './employees-edit-page.scss',
  templateUrl: './employees-edit-page.html',
})
export class EmployeesEditPage implements OnInit {
  
  protected readonly routeService = inject(ActivatedRoute);
  protected readonly routerService = inject(Router);
  protected readonly destroyRef = inject(DestroyRef);
  protected readonly employeeService : EmployeeService = inject(EmployeeService);
  protected readonly employeeDtoMapper : EmployeeDtoMapper = inject(EmployeeDtoMapper);
  protected readonly roleService : IRoleRepository = inject(RoleService);
  protected readonly roleDtoMapper : RoleDtoMapper = inject(RoleDtoMapper);

  protected readonly employeeEditPanel = viewChild(EmployeeEditPanel);
  protected readonly lastEditedEmployee = signal<Employee | null>(null);
  private readonly roles = signal<Role[]>([]);
  protected readonly roleOptions = computed<SelectOption<number>[]>(() =>
    this.roles().map((role) => ({ value: role.id, label: role.name })),
  );

  ngOnInit(): void {

    this.roleService.getRoles().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (res) => {
        this.roles.set(this.roleDtoMapper.ToRoleEntities(res));
      },
      error: (error) => {
        console.error(error);
      }
    });

    this.routeService.params.subscribe((params) => {

      if(Number.isNaN(+params['id']))
        return;

      this.employeeService.getEmployeeById(+params['id']).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: (res) => {
          this.lastEditedEmployee.set(this.employeeDtoMapper.ToEmployeeEntity(res));
        },
        error: (error) => {
          this.routerService.navigate(['..', 'edit/:id'], { relativeTo: this.routeService });
          console.error(error);
        }
      });
    });
  }

  protected handleUpdateEmployee(event : {id: number, obj: EmployeeUpdateDto}) {
    this.employeeService.updateEmployee(event.id, event.obj)
    .pipe(takeUntilDestroyed(this.destroyRef))
    .subscribe({
        next: (res) => {
          this.exitEdit();
        },
        error: (error) => {
          this.employeeEditPanel()?.handleDisplayErrorMessage(
          getAlreadyExistsMessage(error, 'employee') ?? getSaveErrorMessage(error),
        );
          console.error(error);
        }
    });
  }
  protected handleCancelUpdateEmployee() {
    this.exitEdit();
  }

  private exitEdit() {
    this.employeeEditPanel()?.handleFormReset();
    this.lastEditedEmployee.set(null);
    this.routerService.navigate(['../../list'], 
      { relativeTo: this.routeService });
  }

  private isLoading(): boolean {
    return this.lastEditedEmployee() !== null;
  }
}
