import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideCheck } from '@ng-icons/lucide';

@Component({
  selector: 'app-stepper',
  imports: [CommonModule, NgIcon],
  providers: [provideIcons({ lucideCheck })],
  templateUrl: './stepper.html',
  styleUrl: './stepper.css',
})
export class Stepper {
  @Input() steps: string[] = [];
  @Input() currentStep = 1;

  getStatus(index: number): 'completed' | 'active' | 'pending' {
    const stepNumber = index + 1;
    if (stepNumber < this.currentStep) return 'completed';
    if (stepNumber === this.currentStep) return 'active';
    return 'pending';
  }
}