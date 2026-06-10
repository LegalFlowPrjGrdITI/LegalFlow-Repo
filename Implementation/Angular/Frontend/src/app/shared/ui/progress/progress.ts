import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-progress',
  imports: [CommonModule],
  templateUrl: './progress.html',
  styleUrl: './progress.css',
})
export class Progress {
  @Input() progress: number = 75;
  @Input() completed: number = 3;
  @Input() total: number = 4;
  @Input() showText = true;
}
