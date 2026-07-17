import { Component, inject } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideScale } from '@ng-icons/lucide';
import { LoadingService } from '../../../core/services/loading-service';
@Component({
  selector: 'app-spinner',
  imports: [NgIcon],
  providers: [
    provideIcons({
      lucideScale,
    }),
  ],
  templateUrl: './spinner.html',
  styleUrl: './spinner.css',
})
export class Spinner {
  loadingService = inject(LoadingService);
}
