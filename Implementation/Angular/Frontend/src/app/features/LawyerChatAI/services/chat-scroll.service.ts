import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ChatScrollService {
  scrollToBottom(container: HTMLElement | null | undefined): void {
    if (!container) return;

    requestAnimationFrame(() => {
      container.scrollTop = container.scrollHeight;
    });
  }

  scrollToTop(container: HTMLElement | null | undefined): void {
    if (!container) return;

    container.scrollTop = 0;
  }

  isNearBottom(container: HTMLElement | null | undefined, threshold = 100): boolean {
    if (!container) return false;

    return container.scrollHeight - container.scrollTop - container.clientHeight <= threshold;
  }

  scrollIfNearBottom(container: HTMLElement | null | undefined, threshold = 100): void {
    if (this.isNearBottom(container, threshold)) {
      this.scrollToBottom(container);
    }
  }
}
