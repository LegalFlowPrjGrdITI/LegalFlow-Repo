import { Component, signal, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { 
  lucideScale, lucideLayoutDashboard, lucideBriefcase, lucideFileText, 
  lucideBrainCircuit, lucideCalendar, lucideSettings, lucideBell, 
  lucideChevronDown, lucideArrowRight, lucideDownload, lucideInfo, 
  lucideAlertTriangle, lucideMenu, lucideX
} from '@ng-icons/lucide';

@Component({
  selector: 'app-issue-detail',
  standalone: true,
  imports: [NgIcon],
  providers: [
    provideIcons({ 
      lucideScale, lucideLayoutDashboard, lucideBriefcase, lucideFileText, 
      lucideBrainCircuit, lucideCalendar, lucideSettings, lucideBell, 
      lucideChevronDown, lucideArrowRight, lucideDownload, lucideInfo, 
      lucideAlertTriangle, lucideMenu, lucideX
    })
  ],
  templateUrl: './issue-details.html',
  styleUrls: ['./issue-details.css']
})
export class IssueDetailComponent {
  private readonly router = inject(Router);

  readonly dynamicDetails = signal<Record<string, any>>(this.getInitialData());

  readonly objectKeys = computed(() => Object.keys(this.dynamicDetails()));

  private getInitialData(): Record<string, any> {
    const navigation = this.router.getCurrentNavigation();
    const stateData = navigation?.extras.state?.['data'];

    if (stateData) {
      return stateData;
    }

    return {
      "عنوان المشكلة": "عدم وضوح آلية فض النزاعات في عقد البيع",
      "تاريخ الاكتشاف": "15 ديسمبر 2026",
      "نوع المستند": "عقد بيع عقار",
      "درجة الخطورة": "عالية",
      "الوصف التفصيلي": "العقد لا يتضمن آلية واضحة ومحددة لفض النزاعات التي قد تنشأ بين الطرفين أثناء التنفيذ.",
      "المادة القانونية المخالفة": "المادة 123 من نظام العقود التجاري",
      "التأثير المحتمل": "تعقيدات قانونية متوقعة وزيادة التكاليف القضائية مستقبلاً",
      "الحلول المقترحة": "إضافة بند فض النزاعات بالتراضي أولاً ثم اللجوء للتحكيم أو المحكمة المختصة"
    };
  }

  goBack(): void {
    this.router.navigate(['/upload']);
  }
}