import { Customer } from '@domain/Customers/customer';
import { Employee } from '@domain/Employees/employee';
import { User } from '@domain/Shared/user';

export const TEST_USER: User = {
  id: 1,
  firstName: 'John',
  lastName: 'Doe',
  email: null,
  phoneNumber: null,
  address: null,
  city: null,
  zipCode: null,
  country: null,
  birthDate: null,
  allowMarketing: false,
};

export const TEST_CUSTOMER: Customer = {
  id: 1,
  userId: TEST_USER.id,
  vatNumber: null,
  isActive: true,
  user: TEST_USER,
};

export const TEST_EMPLOYEE: Employee = {
  id: 1,
  userId: TEST_USER.id,
  hiredAt: new Date(2024, 0, 1),
  contractEndAt: null,
  isActive: true,
  user: TEST_USER,
  role: { id: 1, name: 'Admin', normalizedName: 'ADMIN' },
};
