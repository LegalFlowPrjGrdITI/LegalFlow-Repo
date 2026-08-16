import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideLightbulb,
  lucideInfo,
  lucideHelpCircle,
  lucideAlertCircle
} from '@ng-icons/lucide';

@Component({
  selector: 'app-ui-tips-card',
  standalone: true,
  imports: [CommonModule, NgIcon],
  providers: [
    provideIcons({
      lucideLightbulb,
      lucideInfo,
      lucideHelpCircle,
      lucideAlertCircle
    })
  ],
  templateUrl: './ui-tips-card.html',
  styleUrl: './ui-tips-card.css'
})
export class UiTipsCardComponent {

  @Input({ required: true }) title: string = '';
  @Input() icon: string = 'lucideLightbulb';
  @Input() tips: string[] = [];

}