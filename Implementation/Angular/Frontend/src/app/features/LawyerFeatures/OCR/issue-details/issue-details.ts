import { JsonPipe } from '@angular/common';
import { Component, computed, ElementRef, inject, signal, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideAlertTriangle,
  lucideArrowRight,
  lucideBell,
  lucideBrainCircuit,
  lucideBriefcase,
  lucideCalendar,
  lucideChevronDown,
  lucideDownload,
  lucideFileText,
  lucideInfo,
  lucideLayoutDashboard,
  lucideMenu,
  lucideScale,
  lucideSettings,
  lucideX,
} from '@ng-icons/lucide';

import html2pdf from 'html2pdf.js';

@Component({
  selector: 'app-issue-detail',
  standalone: true,
  imports: [NgIcon, JsonPipe], // إضافة JsonPipe هنا
  providers: [
    provideIcons({
      lucideScale,
      lucideLayoutDashboard,
      lucideBriefcase,
      lucideFileText,
      lucideBrainCircuit,
      lucideCalendar,
      lucideSettings,
      lucideBell,
      lucideChevronDown,
      lucideArrowRight,
      lucideDownload,
      lucideInfo,
      lucideAlertTriangle,
      lucideMenu,
      lucideX,
    }),
  ],
  templateUrl: './issue-details.html',
  styleUrls: ['./issue-details.css'],
})
export class IssueDetailComponent {
  private readonly router = inject(Router);

  @ViewChild('reportContent', { static: false }) reportContent!: ElementRef;

  readonly dynamicDetails = signal<Record<string, any>>(this.getInitialData());
  readonly objectKeys = computed(() => Object.keys(this.dynamicDetails()));

  // دوال مساعدة للتأكد من نوع البيانات داخل الـ HTML
  isArray(val: any): boolean {
    return Array.isArray(val);
  }

  isObject(val: any): boolean {
    return val !== null && typeof val === 'object';
  }

  private getInitialData(): Record<string, any> {
    const navigation = this.router.getCurrentNavigation();
    const stateData = navigation?.extras.state?.['data'];

    if (stateData) {
      localStorage.setItem('latest_legal_analysis', JSON.stringify(stateData));
      return stateData;
    }

    const savedData = localStorage.getItem('latest_legal_analysis');
    if (savedData) {
      try {
        return JSON.parse(savedData);
      } catch (e) {
        console.error('Failed to parse saved analysis data', e);
      }
    }

    return {
      'عنوان المشكلة': 'تناقضات في شروط فسخ العقد وقطع المرافق وصيانة العين المؤجرة',
      'درجة الخطورة': 'عالية',
      'الوصف التفصيلي':
        'وجود بند يتيح للمؤجر قطع المرافق ودخول العين دون حكم قضائي، بالإضافة للتناقض بين التزامات المؤجر والشروط الإضافية بشأن الترميمات الجسيمة.',
      'المادة القانونية المخالفة': 'المادتين 567 و 586 من القانون المدني المصري، والمادة 563.',
      'التأثير المحتمل': 'إلقاء أعباء مالية غير عادلة وتعارض البنود عند النزاع القضائي.',
      'الحلول المقترحة': [
        'تعديل بند الفسخ ليكون بحكم قضائي أو إعذار رسمي.',
        'حذف شرط قطع المرافق والدخول الجبري للعين المؤجرة.',
        'تعديل بند الترميمات الجسيمة لتكون على المؤجر وفقاً للقانون.',
        'إزالة التناقض بين حظر التأجير من الباطن وتجويزه.',
      ],
    };
  }

  goBack(): void {
    this.router.navigate(['/lawyer/ocr']);
  }

  downloadPDF(): void {
    const element = this.reportContent.nativeElement;

    const options = {
      margin: [10, 10, 10, 10] as [number, number, number, number],
      filename: `Legal_Analysis_Report_${Date.now()}.pdf`,
      image: { type: 'jpeg' as const, quality: 0.98 },
      html2canvas: { scale: 2, useCORS: true },
      jsPDF: { unit: 'mm', format: 'a4', orientation: 'landscape' as const },
    };

    html2pdf().set(options).from(element).save();
  }
}
