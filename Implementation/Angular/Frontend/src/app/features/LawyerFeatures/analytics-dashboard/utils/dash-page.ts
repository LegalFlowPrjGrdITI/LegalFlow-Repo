import { DestroyRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';

export function dashSubscribe<T>(
  destroyRef: DestroyRef,
  source: Observable<T>,
  next: (value: T) => void,
): void {
  source.pipe(takeUntilDestroyed(destroyRef)).subscribe({
    next,
    error: () => undefined,
  });
}
