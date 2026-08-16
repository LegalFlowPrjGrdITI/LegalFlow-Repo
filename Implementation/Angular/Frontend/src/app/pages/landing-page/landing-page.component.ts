import { Component, OnInit, OnDestroy, Inject, PLATFORM_ID, HostListener } from '@angular/core';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-landing-page',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './landing-page.component.html',
  styleUrl: './landing-page.component.css'
})
export class LandingPageComponent implements OnInit, OnDestroy {

  navScrolled = false;
  mobileOpen  = false;

  private chatInterval: any;
  private msgIndex = 1;
  private revealObs: IntersectionObserver | null = null;

  @HostListener('window:scroll')
  onScroll() {
    this.navScrolled = window.scrollY > 60;
  }

  chatMessages = [
    { role: 'ai',   text: 'مرحباً! أنا المحامي الذكي من مرجع. كيف يمكنني مساعدتك اليوم؟' },
    { role: 'user', text: 'ما هي حقوقي في حالة فسخ عقد الإيجار من قِبل المالك؟' },
    { role: 'ai',   text: 'بناءً على المادة 563 من القانون المدني، يحق للمستأجر المطالبة بالتعويض المناسب مع إشعار مسبق لا يقل عن 3 أشهر.' },
  ];
  visibleMessages: typeof this.chatMessages = [];

  stats = [
    { value: '10x',  label: 'أسرع في مراجعة العقود' },
    { value: '85%',  label: 'توفير في وقت صياغة المذكرات' },
    { value: '100%', label: 'مدعوم بمراجع قانونية حقيقية' },
    { value: '24/7', label: 'متاح على مدار الساعة' },
  ];

  problems = [
    { faIcon: 'fa-solid fa-boxes-stacked', title: 'فوضى الملفات الورقية',  desc: 'آلاف الوثائق غير مرتبة تضيع فيها المعلومات الحرجة وتستهلك ساعات من البحث.' },
    { faIcon: 'fa-solid fa-clock',         title: 'مراجعة العقود يدوياً',   desc: 'المحامي يقضي ساعات في قراءة عقود كاملة بحثاً عن بنود خطرة ربما تفوته.' },
    { faIcon: 'fa-solid fa-pen-to-square', title: 'كتابة المذكرات من الصفر', desc: 'إعادة صياغة نفس أنواع المذكرات مراراً رغم تشابه القضايا وإهدار الوقت.' },
    { faIcon: 'fa-solid fa-magnifying-glass', title: 'البحث القانوني البطيء', desc: 'البحث في آلاف المواد والأحكام يدوياً يستغرق وقتاً ثميناً لا يعوّض.' },
  ];

  solutions = [
    { faIcon: 'fa-solid fa-tablet-screen-button', title: 'إدارة رقمية متكاملة',    desc: 'كل قضاياك ومستنداتك ومواعيدك في لوحة واحدة قابلة للبحث والفلترة' },
    { faIcon: 'fa-solid fa-file-image',           title: 'OCR للمستندات العربية',  desc: 'حوّل الصور والمستندات الممسوحة لنصوص قابلة للتحليل بدقة عالية' },
    { faIcon: 'fa-solid fa-triangle-exclamation', title: 'تحليل آلي للعقود',       desc: 'يكشف البنود الخطرة والناقصة في ثوانٍ ويقترح صياغات بديلة' },
    { faIcon: 'fa-solid fa-file-pen',             title: 'توليد المذكرات القانونية', desc: 'أدخل وقائع القضية واحصل على مذكرة دفاع أو دعوى قضائية كاملة في ثوانٍ' },
    { faIcon: 'fa-solid fa-book-open',            title: 'بحث مدعوم بالـ RAG',      desc: 'إجابات مستندة لنصوص حقيقية من القانون المدني والجنائي المصري' },
    { faIcon: 'fa-solid fa-robot',                title: 'وكيل ذكاء اصطناعي',      desc: 'ينسق بين أدوات الذكاء الاصطناعي ويختار الأداة الصحيحة تلقائياً' },
  ];

  lawyerFeatures = [
    { faIcon: 'fa-solid fa-folder-open',   title: 'لوحة إدارة القضايا',        desc: 'تتبع جميع قضاياك ومستنداتك ومواعيدك في مكان واحد متكامل.' },
    { faIcon: 'fa-solid fa-file-image',    title: 'رفع المستندات وتحليلها بـ OCR', desc: 'حوّل صور الوثائق إلى نصوص قابلة للتحليل بدقة عالية في اللغة العربية.' },
    { faIcon: 'fa-solid fa-shield-halved', title: 'كشف مخاطر العقود',           desc: 'يحلل العقد آلياً ويميز البنود الخطرة والناقصة بتقرير مرئي فوري.' },
    { faIcon: 'fa-solid fa-file-pen',      title: 'توليد المسودات القانونية',    desc: 'أنشئ مذكرات دفاع وعقوداً ودعاوى في ثوانٍ بناءً على وقائع القضية.' },
    { faIcon: 'fa-solid fa-book-open',     title: 'بحث قانوني بالـ RAG',         desc: 'إجابات مدعومة بنصوص حقيقية من القانون المصري مع ذكر المرجع.' },
    { faIcon: 'fa-solid fa-robot',         title: 'وكيل الذكاء الاصطناعي',      desc: 'يحدد نوع المستند ويختار الأداة المناسبة تلقائياً دون تدخل منك.' },
  ];

  clientFeatures = [
    { faIcon: 'fa-solid fa-magnifying-glass-location', title: 'البحث عن محامٍ',       desc: 'ابحث عن محامٍ حسب التخصص والموقع وتقييمات الموكلين.' },
    { faIcon: 'fa-solid fa-chart-line',                title: 'تتبع مراحل القضية',     desc: 'تابع جلساتك وتحديثات قضيتك في الوقت الفعلي.' },
    { faIcon: 'fa-solid fa-file-circle-question',      title: 'شرح المستندات',         desc: 'ارفع أي وثيقة قانونية واحصل على شرح مبسط بلغة سهلة.' },
    { faIcon: 'fa-solid fa-comments',                  title: 'المساعد القانوني الذكي', desc: 'اسأل أي سؤال قانوني واحصل على إجابة موثوقة مستندة للقانون المصري.' },
  ];

  steps = [
    { num: '01', faIcon: 'fa-solid fa-cloud-arrow-up', title: 'رفع المستند',              desc: 'PDF أو صورة أو Word بنقرة واحدة.' },
    { num: '02', faIcon: 'fa-solid fa-font',           title: 'استخراج النص بالـ OCR',   desc: 'تحويل أي وثيقة لنص قابل للتحليل بدقة عالية.' },
    { num: '03', faIcon: 'fa-solid fa-robot',          title: 'معالجة الذكاء الاصطناعي', desc: 'وكيل ذكي يحدد نوع المستند ويختار الأداة الصحيحة.' },
    { num: '04', faIcon: 'fa-solid fa-lightbulb',      title: 'رؤى قانونية فورية',       desc: 'تقارير مخاطر، مسودات، بيانات منظمة ومراجع قانونية.' },
  ];

  constructor(@Inject(PLATFORM_ID) private pid: object) {}

  ngOnInit(): void {
    if (!isPlatformBrowser(this.pid)) return;
    this.visibleMessages = [this.chatMessages[0]];
    this.chatInterval = setInterval(() => {
      if (this.msgIndex < this.chatMessages.length) {
        this.visibleMessages = [...this.visibleMessages, this.chatMessages[this.msgIndex++]];
      } else {
        this.visibleMessages = [this.chatMessages[0]];
        this.msgIndex = 1;
      }
    }, 2400);
    this.initReveal();
  }

  ngOnDestroy(): void {
    if (this.chatInterval) clearInterval(this.chatInterval);
    this.revealObs?.disconnect();
  }

  toggleMobile(): void {
    this.mobileOpen = !this.mobileOpen;
  }

  scroll(id: string): void {
    this.mobileOpen = false;
    document.getElementById(id)?.scrollIntoView({ behavior: 'smooth' });
  }

  private initReveal(): void {
    this.revealObs = new IntersectionObserver(entries => {
      entries.forEach(e => { if (e.isIntersecting) e.target.classList.add('lp-in'); });
    }, { threshold: 0.1 });
    setTimeout(() => {
      document.querySelectorAll('.lp-reveal').forEach(el => this.revealObs!.observe(el));
    }, 200);
  }
}