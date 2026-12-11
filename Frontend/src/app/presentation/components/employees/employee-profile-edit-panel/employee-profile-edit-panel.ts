import { Component, output, signal } from '@angular/core';
import { FormTextInput } from '@components/shared/form-text-input/form-text-input';
import { apply, form, FormRoot, required, validate } from '@angular/forms/signals';
import { passwordValidationSchema } from '@/app/presentation/forms/validations/auth/loginValidationSchema';
import { DEFAULT_ERROR_MESSAGE } from '@/app/infrastructure/utilities/api-error-utility';

// Password change form of the profile page ("Security" card).
// The page calls the API, then `handleSubmitSuccess()` or `handleDisplayErrorMessage()`.
@Component({
  imports: [FormTextInput, FormRoot],
  selector: 'app-employee-profile-edit-panel',
  styleUrl: './employee-profile-edit-panel.scss',
  templateUrl: './employee-profile-edit-panel.html',
})
export class EmployeeProfileEditPanel {
  public readonly onUpdateProfilePasswordEvent = output<{
    currentPassword: string;
    newPassword: string;
  }>();

  protected readonly errorMessage = signal<string | null>(null);
  protected readonly displaySuccessMessage = signal<boolean>(false);
  protected readonly isSubmitting = signal<boolean>(false);

  private readonly INITIAL_MODEL = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: '',
  };
  protected passwordModel = signal({ ...this.INITIAL_MODEL });

  protected passwordForm = form(
    this.passwordModel,
    (schemaPath) => {
      apply(schemaPath.currentPassword, passwordValidationSchema);
      apply(schemaPath.newPassword, passwordValidationSchema);

      validate(schemaPath.newPassword, ({ value, valueOf }) => {
        const currentPassword = valueOf(schemaPath.currentPassword);
        if (!value() || !currentPassword || value() !== currentPassword) return undefined;
        return {
          kind: 'password-unchanged',
          message: 'The new password must be different from the current one !',
        };
      });

      required(schemaPath.confirmPassword, { message: 'Please confirm the new password.' });
      validate(schemaPath.confirmPassword, ({ value, valueOf }) => {
        const newPassword = valueOf(schemaPath.newPassword);
        if (!value() || !newPassword || value() === newPassword) return undefined;
        return { kind: 'password-confirm', message: 'The password does not match !' };
      });
    },
    {
      submission: {
        action: async (model) => {
          const { currentPassword, newPassword } = model().value();
          this.hideMessages();
          this.isSubmitting.set(true);
          this.onUpdateProfilePasswordEvent.emit({ currentPassword, newPassword });
        },
      },
    },
  );

  protected handleClear(event: Event) {
    event.preventDefault();
    this.hideMessages();
    this.resetForm();
  }

  public handleSubmitSuccess() {
    this.isSubmitting.set(false);
    this.resetForm();
    this.displaySuccessMessage.set(true);
  }

  public handleDisplayErrorMessage(message: string = DEFAULT_ERROR_MESSAGE) {
    this.isSubmitting.set(false);
    this.displaySuccessMessage.set(false);
    this.errorMessage.set(message);
  }

  private hideMessages() {
    this.errorMessage.set(null);
    this.displaySuccessMessage.set(false);
  }

  private resetForm() {
    this.passwordForm().reset({ ...this.INITIAL_MODEL });
  }
}
