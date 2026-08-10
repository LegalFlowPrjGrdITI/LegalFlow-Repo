import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-consultation-loading',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './consultation-loading.html',
  styleUrl: './consultation-loading.css',
})
export class ConsultationLoading {
  private readonly route = inject(ActivatedRoute);
  consultationType = this.route.snapshot.queryParamMap.get('type') ?? 'written';
}