import { Component, inject, Input } from '@angular/core';
import { LoadingService } from '../../../core/services/loading-service';

@Component({
  selector: 'app-spinner',
  standalone: true,
  imports: [],
  templateUrl: './spinner.html',
  styleUrl: './spinner.css',
})
export class Spinner {
  loadingService = inject(LoadingService);

  @Input() message: string = 'جاري معالجة الطلب...';
}
