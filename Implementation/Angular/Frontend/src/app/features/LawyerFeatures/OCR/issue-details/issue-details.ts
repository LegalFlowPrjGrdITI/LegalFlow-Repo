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

  /** كل الثغرات المكتشفة — عنصر لكل ثغرة */
  readonly issues = signal<Record<string, any>[]>(this.getInitialData());

  readonly issuesCount = computed(() => this.issues().length);

  /** مفاتيح ثغرة بعينها (الحقول اللي رجّعها الـ AI) */
  keysOf(issue: Record<string, any>): string[] {
    return Object.keys(issue ?? {});
  }

  /** عنوان الثغرة للعرض في رأس الكارت */
  issueTitle(issue: Record<string, any>, index: number): string {
    return (
      issue?.['عنوان المشكلة'] ??
      issue?.['العنوان'] ??
      issue?.['title'] ??
      `ثغرة رقم ${index + 1}`
    );
  }

  // دوال مساعدة للتأكد من نوع البيانات داخل الـ HTML
  isArray(val: any): boolean {
    return Array.isArray(val);
  }

  isObject(val: any): boolean {
    return val !== null && typeof val === 'object';
  }

  /**
   * الـ AI بيرجّع الحلول أحيانًا كنصوص وأحيانًا كأوبجكت
   * زي { "البند": "...", "التعديل المقترح": "..." }.
   * القالب كان بيدوّر على مفاتيح إنجليزية بس (text/solution/description)
   * فبيقع على "| json" ويطبع الأوبجكت خام قدام المحامي.
   */
  formatSolution(item: any): string {
    if (item === null || item === undefined) {
      return '';
    }

    if (typeof item === 'string') {
      return item;
    }

    if (typeof item !== 'object') {
      return String(item);
    }

    const clause =
      item['البند'] ?? item['الشرط'] ?? item.clause ?? item.title ?? null;

    const fix =
      item['التعديل المقترح'] ??
      item['الحل المقترح'] ??
      item['التعديل'] ??
      item.text ??
      item.solution ??
      item.description ??
      item.suggestion ??
      null;

    if (clause && fix) {
      return `${clause} — ${fix}`;
    }

    if (fix) {
      return String(fix);
    }

    // أي شكل تاني: نعرض القيم بدل ما نطبع JSON
    const values = Object.values(item).filter(
      (v) => typeof v === 'string' && v.trim().length > 0
    );

    return values.length ? values.join(' — ') : '';
  }

  /** تسمية البند لو الحل جاي كأوبجكت — بتتعرض بخط عريض */
  solutionClause(item: any): string | null {
    if (!item || typeof item !== 'object') {
      return null;
    }

    return item['البند'] ?? item['الشرط'] ?? item.clause ?? item.title ?? null;
  }

  /** نص التعديل بدون اسم البند */
  solutionFix(item: any): string {
    if (!item || typeof item !== 'object') {
      return this.formatSolution(item);
    }

    return (
      item['التعديل المقترح'] ??
      item['الحل المقترح'] ??
      item['التعديل'] ??
      item.text ??
      item.solution ??
      item.description ??
      item.suggestion ??
      this.formatSolution(item)
    );
  }

  private getInitialData(): Record<string, any>[] {
    const navigation = this.router.getCurrentNavigation();
    const stateData = navigation?.extras.state?.['data'];

    if (stateData) {
      localStorage.setItem('latest_legal_analysis', JSON.stringify(stateData));
      return this.normalize(stateData);
    }

    const savedData = localStorage.getItem('latest_legal_analysis');

    if (savedData) {
      try {
        return this.normalize(JSON.parse(savedData));
      } catch (e) {
        console.error('Failed to parse saved analysis data', e);
      }
    }

    return [];
  }

  /** يقبل مصفوفة (الشكل الجديد) أو أوبجكت واحد (تحليلات قديمة محفوظة) */
  private normalize(data: any): Record<string, any>[] {
    if (Array.isArray(data)) {
      return data.filter((x) => x && typeof x === 'object');
    }

    if (data && typeof data === 'object') {
      return [data];
    }

    return [];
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
