import { Component, OnInit, OnDestroy, Inject, PLATFORM_ID } from '@angular/core';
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

  private chatInterval: any;
  private msgIndex = 1;
  private revealObserver: IntersectionObserver | null = null;

  chatMessages = [
    { role: 'ai',   text: 'مرحباً! أنا المحامي الذكي. كيف يمكنني مساعدتك اليوم؟' },
    { role: 'user', text: 'ما هي حقوقي في حالة فسخ عقد الإيجار من قِبل المالك؟' },
    { role: 'ai',   text: 'بناءً على المادة 563 من القانون المدني المصري، يحق للمستأجر المطالبة بالتعويض المناسب...' },
  ];
  visibleMessages: typeof this.chatMessages = [];

  problems = [
    { icon: '📁', title: 'فوضى الملفات الورقية',       desc: 'آلاف الوثائق غير مرتبة تضيع فيها المعلومات الحرجة وتستهلك ساعات من البحث.' },
    { icon: '⏱️', title: 'مراجعة العقود يدوياً',        desc: 'المحامي يقضي ساعات في قراءة عقود كاملة بحثاً عن بنود خطرة ربما تفوته.' },
    { icon: '✍️', title: 'كتابة المذكرات من الصفر',     desc: 'إعادة صياغة نفس أنواع المذكرات مراراً رغم تشابه القضايا وإهدار الوقت.' },
    { icon: '🔍', title: 'البحث القانوني البطيء',        desc: 'البحث في آلاف المواد والأحكام يدوياً يستغرق وقتاً ثميناً لا يعوّض.' },
  ];

  lawyerFeatures = [
    { icon: '🏛️', title: 'لوحة إدارة القضايا',         desc: 'تتبع جميع قضاياك ومستنداتك ومواعيدك في مكان واحد متكامل.' },
    { icon: '📄', title: 'رفع المستندات وتحليلها بـ OCR', desc: 'حوّل صور الوثائق إلى نصوص قابلة للتحليل بدقة عالية في اللغة العربية.' },
    { icon: '⚠️', title: 'كشف مخاطر العقود',            desc: 'يحلل العقد آلياً ويميز البنود الخطرة والناقصة بتقرير مرئي فوري.' },
    { icon: '✍️', title: 'توليد المسودات القانونية',     desc: 'أنشئ مذكرات دفاع وعقوداً ودعاوى في ثوانٍ بناءً على وقائع القضية.' },
    { icon: '📚', title: 'بحث قانوني بالـ RAG',           desc: 'إجابات مدعومة بنصوص حقيقية من القانون المصري مع ذكر المرجع.' },
    { icon: '🤖', title: 'وكيل الذكاء الاصطناعي',       desc: 'يحدد نوع المستند ويختار الأداة المناسبة تلقائياً دون تدخل منك.' },
  ];

  clientFeatures = [
    { icon: '🔎', title: 'البحث عن محامٍ',        desc: 'ابحث عن محامٍ حسب التخصص والموقع وتقييمات الموكلين.' },
    { icon: '📊', title: 'تتبع مراحل القضية',      desc: 'تابع جلساتك وتحديثات قضيتك في الوقت الفعلي.' },
    { icon: '📑', title: 'شرح المستندات',          desc: 'ارفع أي وثيقة قانونية واحصل على شرح مبسط بلغة سهلة.' },
    { icon: '💬', title: 'المساعد القانوني الذكي', desc: 'اسأل أي سؤال قانوني واحصل على إجابة موثوقة مستندة للقانون المصري.' },
  ];

  steps = [
    { num: '01', icon: '⬆️', title: 'رفع المستند',            desc: 'PDF أو صورة أو Word بنقرة واحدة.' },
    { num: '02', icon: '🔤', title: 'استخراج النص بالـ OCR',  desc: 'تحويل أي وثيقة لنص قابل للتحليل بدقة عالية.' },
    { num: '03', icon: '🤖', title: 'معالجة الذكاء الاصطناعي', desc: 'وكيل ذكي يحدد نوع المستند ويختار الأداة الصحيحة.' },
    { num: '04', icon: '✅', title: 'رؤى قانونية فورية',      desc: 'تقارير مخاطر، مسودات، بيانات منظمة ومراجع قانونية.' },
  ];

  stats = [
    { value: '10x',  label: 'أسرع في مراجعة العقود' },
    { value: '85%',  label: 'توفير في وقت صياغة المذكرات' },
    { value: '100%', label: 'مدعوم بمراجع قانونية حقيقية' },
    { value: '24/7', label: 'متاح على مدار الساعة' },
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
    }, 2200);
    this.initReveal();
  }

  ngOnDestroy(): void {
    if (this.chatInterval) clearInterval(this.chatInterval);
    this.revealObserver?.disconnect();
  }

  private initReveal(): void {
    this.revealObserver = new IntersectionObserver(entries => {
      entries.forEach(e => { if (e.isIntersecting) e.target.classList.add('lp-in'); });
    }, { threshold: 0.1 });
    setTimeout(() => {
      document.querySelectorAll('.lp-reveal').forEach(el => this.revealObserver!.observe(el));
    }, 200);
  }

  scroll(id: string): void {
    document.getElementById(id)?.scrollIntoView({ behavior: 'smooth' });
  }
}