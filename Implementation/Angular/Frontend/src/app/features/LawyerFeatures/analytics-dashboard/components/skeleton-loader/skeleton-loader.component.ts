import { Component, input } from '@angular/core';

@Component({
  selector: 'dash-skeleton',
  standalone: true,
  template: `<div class="skeleton-line" [style.width.%]="width()" [style.height.px]="height()"></div>`,
  styles: [
    `
      .skeleton-line {
        border-radius: 6px;
        background: linear-gradient(90deg, #eef1f5 25%, #e2e8f0 50%, #eef1f5 75%);
        background-size: 200% 100%;
        animation: dash-shimmer 1.4s infinite;
      }
      @keyframes dash-shimmer {
        0% {
          background-position: 200% 0;
        }
        100% {
          background-position: -200% 0;
        }
      }
    `,
  ],
})
export class SkeletonLoaderComponent {
  readonly width = input(100);
  readonly height = input(16);
}
