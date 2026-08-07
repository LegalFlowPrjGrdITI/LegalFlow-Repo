import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-ui-tips-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ui-tips-card.html',
  styleUrl: './ui-tips-card.css'
})
export class UiTipsCardComponent {

  @Input({ required: true })
  title = '';

  @Input()
  icon = '💡';

  @Input()
  tips: string[] = [];

}