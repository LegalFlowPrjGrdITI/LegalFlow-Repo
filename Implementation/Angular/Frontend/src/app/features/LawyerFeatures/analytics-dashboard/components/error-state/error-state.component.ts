import { Component, input, output } from '@angular/core';

@Component({
  selector: 'dash-error-state',
  standalone: true,
  template: `
    <div class="error-state">
      <div class="error-state-icon">!</div>
      <p class="error-state-title">{{ title() }}</p>
      @if (message()) {
        <p class="error-state-message">{{ message() }}</p>
      }
      @if (retryable()) {
        <button class="btn-retry" type="button" (click)="retry.emit()">إعادة المحاولة</button>
      }
    </div>
  `,
  styles: [
    `
      .error-state {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: 0.5rem;
        padding: 3rem 1.5rem;
        text-align: center;
      }
      .error-state-icon {
        width: 52px;
        height: 52px;
        border-radius: 50%;
        background: #fee2e2;
        color: var(--dashboard-danger, #dc3545);
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.6rem;
        font-weight: 700;
      }
      .error-state-title {
        font-weight: 700;
        color: var(--dashboard-text-primary, #1f2937);
      }
      .error-state-message {
        font-size: 0.875rem;
        color: var(--dashboard-text-secondary, #6b7280);
        max-width: 380px;
      }
      .btn-retry {
        margin-top: 0.5rem;
        border: none;
        background: var(--dashboard-primary, #173b63);
        color: #fff;
        padding: 0.5rem 1.4rem;
        border-radius: 8px;
        font-family: inherit;
        font-weight: 700;
        cursor: pointer;
        transition: opacity 0.2s;
      }
      .btn-retry:hover {
        opacity: 0.88;
      }
    `,
  ],
})
export class ErrorStateComponent {
  readonly title = input('حدث خطأ أثناء تحميل البيانات');
  readonly message = input('');
  readonly retryable = input(false);
  readonly retry = output<void>();
}
