import { Employee } from '@/app/domain/Employees/employee';
import { EmptyStringPlaceholderPipe } from '@/app/appCore/pipes/empty-string-placeholder-pipe';
import { DateUtilityService } from '@/app/infrastructure/utilities/date-utility-service';
import { DatePipe } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';

// A contract that ends within this number of days is highlighted.
const CONTRACT_ENDING_SOON_DAYS: number = 60;
const DAY_IN_MS: number = 24 * 60 * 60 * 1000;

@Component({
  imports: [EmptyStringPlaceholderPipe, DatePipe],
  selector: 'app-employee-profile-summary',
  styleUrl: './employee-profile-summary.scss',
  templateUrl: './employee-profile-summary.html',
})
export class EmployeeProfileSummary {
  private readonly dateUtilityService = inject(DateUtilityService);

  public readonly employee = input.required<Employee>();

  protected readonly fullName = computed(() => {
    const user = this.employee().user;
    return [user.firstName, user.lastName].filter((name) => !!name).join(' ');
  });

  protected readonly initials = computed(() => {
    const user = this.employee().user;
    return [user.firstName, user.lastName]
      .map((name) => name?.trim().charAt(0).toUpperCase() ?? '')
      .join('');
  });

  // "tel:" link without the spaces, dots and dashes of the displayed number.
  protected readonly phoneHref = computed(() => {
    const phone = this.employee().user.phoneNumber;
    return phone ? `tel:${phone.replace(/[^\d+]/g, '')}` : null;
  });

  // Second line of the address : "1000 Brussels, Belgium".
  protected readonly cityLine = computed(() => {
    const user = this.employee().user;
    const city = [user.zipCode, user.city].filter((part) => !!part).join(' ');
    return [city, user.country].filter((part) => !!part).join(', ');
  });

  protected readonly seniority = computed(() => {
    const employee = this.employee();
    const today = this.dateUtilityService.getDate();
    const end =
      employee.contractEndAt && employee.contractEndAt < today ? employee.contractEndAt : today;
    return formatDuration(employee.hiredAt, end);
  });

  protected readonly contractStatus = computed<'permanent' | 'ending-soon' | 'ended' | 'fixed'>(
    () => {
      const endAt = this.employee().contractEndAt;
      if (!endAt) return 'permanent';
      const daysLeft = (endAt.getTime() - this.dateUtilityService.getDate().getTime()) / DAY_IN_MS;
      if (daysLeft < 0) return 'ended';
      return daysLeft <= CONTRACT_ENDING_SOON_DAYS ? 'ending-soon' : 'fixed';
    },
  );
}

// "2 years 3 months", "5 months", "Less than a month", or null if the start date is in the future.
function formatDuration(from: Date, to: Date): string | null {
  if (isNaN(from.valueOf()) || from > to) return null;
  let months = (to.getFullYear() - from.getFullYear()) * 12 + to.getMonth() - from.getMonth();
  if (to.getDate() < from.getDate()) months--;
  if (months < 1) return 'Less than a month';

  const years = Math.floor(months / 12);
  const remainingMonths = months % 12;
  const plural = (count: number, unit: string) => `${count} ${unit}${count > 1 ? 's' : ''}`;
  return [years > 0 ? plural(years, 'year') : '', remainingMonths > 0 ? plural(remainingMonths, 'month') : '']
    .filter((part) => part !== '')
    .join(' ');
}
