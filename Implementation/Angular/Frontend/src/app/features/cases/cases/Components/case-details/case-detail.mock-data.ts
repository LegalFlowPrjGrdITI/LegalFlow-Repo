import {
  CaseComment,
  CaseDetail,
  CaseDocument,
  CaseEvent,
  CaseKeyFact,
  CaseParty,
  CaseReminder,
  CaseTab,
  CaseTask,
} from './models';

export const MOCK_CASE: CaseDetail = {
  caseNumber: '1234/2026',
  title: 'نزاع عقاري',
  breadcrumbs: [
    { label: 'لوحة التحكم' },
    { label: 'القضايا' },
    { label: 'تفاصيل القضية' },
  ],
  facts: {
    clientName: 'خالد أحمد السالم',
    caseType: 'عقاري',
    status: { label: 'نشطة', tone: 'success' },
    startDate: 'نوفمبر 15 2024',
    courtName: 'محكمة الرياض الابتدائية',
    riskLevel: 2,
    riskLabel: 'منخفضة',
  },
  summary:
    'نزاع عقاري بين المدعي خالد أحمد السالم والمدعى عليه شركة التطوير العقاري المتحدة حول ملكية قطعة أرض في حي الملقا بالرياض. القضية تتضمن مطالبة بإثبات الملكية وتعويض عن الأضرار الناتجة عن منع الانتفاع بالعقار لمدة تزيد عن عامين.',
};

export const MOCK_PARTIES: CaseParty[] = [
  {
    id: 'party-plaintiff',
    role: 'plaintiff',
    name: 'خالد أحمد السالم',
    isCompany: false,
    idLabel: 'هوية مدنية',
    idNumber: '1234567890',
  },
  {
    id: 'party-defendant',
    role: 'defendant',
    name: 'شركة التطوير العقاري المتحدة',
    isCompany: true,
    idLabel: 'السجل التجاري',
    idNumber: '1010567892',
  },
];

export const MOCK_KEY_FACTS: CaseKeyFact[] = [
  { label: 'الجلسة القادمة', value: 'ديسمبر 20 2024', subValue: '10:00 صباحاً', icon: 'calendar' },
  { label: 'موقع العقار', value: 'حي الملقا', subValue: 'الرياض', icon: 'location' },
  { label: 'قيمة المطالبة', value: '2,500,000 ريال', subValue: 'تعويضات وأضرار', icon: 'money' },
];

export const MOCK_DOCUMENTS: CaseDocument[] = [
  {
    id: 'doc-1',
    name: 'صك الملكية الأصلي',
    type: 'وثيقة رسمية',
    uploadDate: 'نوفمبر 15 2024',
    status: { label: 'مؤكد', tone: 'success' },
    filePath:""
  },
  {
    id: 'doc-2',
    name: 'عقد البيع المبدئي',
    type: 'عقد',
    uploadDate: 'نوفمبر 18 2024',
    status: { label: 'قيد المراجعة', tone: 'warning' },
    filePath:""
  },
  {
    id: 'doc-3',
    name: 'صور الموقع',
    type: 'صور',
    uploadDate: 'نوفمبر 20 2024',
    status: { label: 'مؤكد', tone: 'success' },
    filePath:""
  },
];

export const MOCK_EVENTS: CaseEvent[] = [
  {
    id: 'e-1',
    type: 'filing',
    title: 'تقديم الدعوى',
    date: 'نوفمبر 15 2024',
    description: 'تم تقديم الدعوى رسمياً إلى محكمة الرياض الابتدائية مع جميع المستندات المطلوبة.',
  },
  {
    id: 'e-2',
    type: 'notice',
    title: 'استلام الإشعار',
    date: 'نوفمبر 18 2024',
    description: 'تم استلام إشعار من المحكمة بقبول الدعوى وتحديد موعد الجلسة الأولى.',
  },
  {
    id: 'e-3',
    type: 'meeting',
    title: 'اجتماع فريق العمل',
    date: 'نوفمبر 22 2024',
    description: 'اجتماع مع فريق العمل لمراجعة الاستراتيجية القانونية وتحضير المرافعة.',
  },
  {
    id: 'e-4',
    type: 'hearing',
    title: 'الجلسة الأولى (قادمة)',
    date: 'ديسمبر 20 2024',
    description: 'الجلسة الأولى للنظر في الدعوى أمام محكمة الرياض الابتدائية.',
    isUpcoming: true,
  },
];

export const MOCK_TASKS: CaseTask[] = [
  {
    id: 't-1',
    title: 'مراجعة المستندات الأولية',
    description: 'فحص وتدقيق جميع المستندات المقدمة من العميل',
    status: 'completed',
    assigneeName: 'أحمد محمد',
    dateLabel: 'تم الإنجاز بتاريخ: 16 نوفمبر 2024',
    done: true,
  },
  {
    id: 't-2',
    title: 'إعداد المرافعة الأولية',
    description: 'صياغة المرافعة القانونية للجلسة الأولى',
    status: 'in_progress',
    assigneeName: 'سارة أحمد',
    dateLabel: 'مستهدف: 18 ديسمبر 2024',
    done: false,
  },
  {
    id: 't-3',
    title: 'تحضير الشهود',
    description: 'التواصل مع الشهود وإعدادهم للجلسة',
    status: 'scheduled',
    assigneeName: 'محمد علي',
    dateLabel: 'مستهدف: 15 ديسمبر 2024',
    done: false,
  },
];

export const MOCK_REMINDERS: CaseReminder[] = [
  {
    id: 'r-1',
    title: 'الجلسة الأولى',
    description: 'محكمة الرياض الابتدائية - الدائرة الثانية',
    tone: 'urgent',
    toneLabel: 'عاجل',
    icon: 'calendar',
    dateLabel: 'ديسمبر 20 2024، 10:00 صباحاً',
    noteLabel: 'تذكير قبل يومين من الموعد',
  },
  {
    id: 'r-2',
    title: 'موعد تسليم المرافعة',
    description: 'تسليم المرافعة الأولية للمحكمة',
    tone: 'important',
    toneLabel: 'مهم',
    icon: 'document',
    dateLabel: 'ديسمبر 18 2024، 3:00 مساءً',
    noteLabel: 'تذكير قبل 24 ساعة',
  },
  {
    id: 'r-3',
    title: 'متابعة مع العميل',
    description: 'مكالمة لمناقشة آخر التطورات',
    tone: 'normal',
    toneLabel: 'عادي',
    icon: 'phone',
    dateLabel: 'ديسمبر 10 2024، 2:00 مساءً',
    noteLabel: 'تذكير قبل ساعة واحدة',
  },
  {
    id: 'r-4',
    title: 'مراجعة دورية',
    description: 'مراجعة شهرية لحالة القضية',
    tone: 'done',
    toneLabel: 'مكتمل',
    icon: 'check',
    dateLabel: 'نوفمبر 25 2024',
    noteLabel: 'تم إنجازه في الموعد المحدد',
  },
];

export const MOCK_COMMENTS: CaseComment[] = [
  {
    id: 'c-1',
    authorName: 'أحمد محمد',
    authorInitial: 'أ',
    role: 'lead_lawyer',
    roleLabel: 'محامي رئيسي',
    timeAgo: 'منذ ساعتين',
    content:
      'تم الانتهاء من مراجعة جميع المستندات المقدمة من العميل. هناك حاجة لطلب نسخة إضافية من عقد البيع المبدئي مع التصديق التجاري. سأواصل العمل مع الفريق التجاري لترتيب هذا الأمر.',
    primaryActionLabel: 'رد',
  },
  {
    id: 'c-2',
    authorName: 'سارة أحمد',
    authorInitial: 'س',
    role: 'associate_lawyer',
    roleLabel: 'محامية مساعدة',
    timeAgo: 'أمس',
    content:
      'بدأت في إعداد المرافعة الأولية للقضية. اقترح التركيز على نقطة عدم صحة الإجراءات المتبعة من قبل الشركة المدعى عليها في منع العميل من الانتفاع بالعقار.',
    attachment: { name: 'مسودة_المرافعة_الأولية.docx' },
    primaryActionLabel: 'رد',
  },
  {
    id: 'c-3',
    authorName: 'المحامي AI',
    authorInitial: 'AI',
    role: 'ai',
    roleLabel: 'ذكي',
    timeAgo: 'منذ 3 أيام',
    content:
      'بناءً على تحليل القضية، أنصح بالتركيز على المواد القانونية التالية: المادة 1237 من نظام المعاملات المدنية، والمادة 45 من نظام الأراضي. كما يُنصح بطلب تقرير خبرة عقارية لتقدير الأضرار بدقة.',
    primaryActionLabel: 'مفيد',
  },
];

export const MOCK_TABS: CaseTab[] = [
  { id: 'overview', label: 'نظرة عامة' },
  { id: 'documents', label: 'المستندات' },
  { id: 'timeline', label: 'الجدول الزمني' },
  // { id: 'tasks', label: 'المهام' },
  { id: 'reminders', label: 'التذكيرات' },
  // { id: 'comments', label: 'المحادثات' },
];
