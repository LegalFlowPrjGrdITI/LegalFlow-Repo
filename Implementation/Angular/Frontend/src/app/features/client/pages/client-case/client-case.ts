import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

interface ClientCase {
  id: number;
  title: string;
  type: string;
  caseNumber: string;
  court: string;
  status: 'active' | 'pending' | 'hearing';
  statusText: string;
  currentStage: string;
  nextHearing?: string;
  progress: number;
}

@Component({
  selector: 'app-client-case',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './client-case.html',
  styleUrl: './client-case.css',
})
export class ClientCasesComponent {

  cases: ClientCase[] = [
    {
      id: 1,
      title: 'نزاع إيجار - شقة الإسكندرية',
      type: 'تجارية',
      caseNumber: '1234/2026',
      court: 'محكمة الإسكندرية الابتدائية',
      status: 'active',
      statusText: 'نشطة',
      currentStage: 'المراجعة القانونية',
      nextHearing: '25 مارس 2026 - 10:00 صباحًا',
      progress: 70,
    },

    {
      id: 2,
      title: 'مطالبة مالية - شركة النور',
      type: 'مدنية',
      caseNumber: '852/2026',
      court: 'المحكمة الاقتصادية',
      status: 'pending',
      statusText: 'قيد المراجعة',
      currentStage: 'دراسة الوثائق',
      nextHearing: '30 مارس 2026 - 11:30 صباحًا',
      progress: 40,
    },

    {
      id: 3,
      title: 'قضية أحوال شخصية',
      type: 'أحوال شخصية',
      caseNumber: '542/2026',
      court: 'محكمة الأسرة',
      status: 'hearing',
      statusText: 'جلسة قريبة',
      currentStage: 'جمع الأدلة',
      nextHearing: 'غدًا - 11:30 صباحًا',
      progress: 55,
    },

    {
      id: 4,
      title: 'نزاع تجاري بين شركتين',
      type: 'تجارية',
      caseNumber: '781/2026',
      court: 'المحكمة الاقتصادية',
      status: 'active',
      statusText: 'نشطة',
      currentStage: 'إعداد المذكرات',
      nextHearing: '5 أبريل 2026 - 09:30 صباحًا',
      progress: 82,
    },
  ];

  get totalCases(): number {
    return this.cases.length;
  }

  viewCaseDetails(caseItem: ClientCase): void {
    console.log('View Case Details:', caseItem);

    // هنربط هنا الـ Router بعد ما نعمل Case Details Component
    // this.router.navigate(['/client/cases', caseItem.id]);
  }
}