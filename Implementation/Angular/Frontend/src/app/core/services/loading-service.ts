import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class LoadingService {
  private requests = 0;

  readonly loading = signal(false);

  show() {
    this.requests++;

    if (this.requests === 1) {
      this.loading.set(true);
    }
  }

  hide() {
    this.requests--;

    if (this.requests <= 0) {
      this.requests = 0;
      this.loading.set(false);
    }
  }
}
