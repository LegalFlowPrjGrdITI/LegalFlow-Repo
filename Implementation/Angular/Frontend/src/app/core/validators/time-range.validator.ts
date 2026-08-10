import {
  AbstractControl,
  ValidationErrors,
  ValidatorFn
} from '@angular/forms';

export const timeRangeValidator: ValidatorFn = (
  control: AbstractControl
): ValidationErrors | null => {

  const startAt = control.get('startAt')?.value;
  const endAt = control.get('endAt')?.value;

  if (startAt && endAt && endAt <= startAt) {
    return { endTimeAfterStart: true };
  }

  return null;
};
