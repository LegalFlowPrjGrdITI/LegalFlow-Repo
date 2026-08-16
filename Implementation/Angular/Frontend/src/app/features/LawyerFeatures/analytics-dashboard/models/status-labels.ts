export type BadgeTone = 'neutral' | 'success' | 'warning' | 'danger' | 'info' | 'accent' | 'navy';

export const CASE_STATUS_LABELS: Record<number, string> = {
  0: 'مسودة',
  1: 'نشطة',
  2: 'مفتوحة',
  3: 'قيد التنفيذ',
  4: 'مغلقة',
  5: 'مؤرشفة',
  6: 'مؤجلة',
  7: 'مكسوبة',
  8: 'خاسرة',
};

export const CASE_STATUS_TONES: Record<number, BadgeTone> = {
  0: 'neutral',
  1: 'success',
  2: 'info',
  3: 'warning',
  4: 'neutral',
  5: 'neutral',
  6: 'warning',
  7: 'success',
  8: 'danger',
};

export const SESSION_STATUS_LABELS: Record<number, string> = {
  1: 'مجدولة',
  2: 'مكتملة',
  3: 'ملغاة',
  4: 'مؤجلة',
};

export const SESSION_STATUS_TONES: Record<number, BadgeTone> = {
  1: 'info',
  2: 'success',
  3: 'neutral',
  4: 'warning',
};

export function caseStatusLabel(status: number): string {
  return CASE_STATUS_LABELS[status] ?? 'غير معروف';
}

export function sessionStatusLabel(status: number): string {
  return SESSION_STATUS_LABELS[status] ?? 'غير معروف';
}

export function riskLevelLabel(value: string | null | undefined): string {
  const v = value?.trim().toLowerCase();
  switch (v) {
    case 'high':
    case 'عالى':
    case 'عالي':
    case 'مرتفع':
      return 'مرتفع';
    case 'medium':
    case 'متوسط':
      return 'متوسط';
    case 'low':
    case 'منخفض':
      return 'منخفض';
    default:
      return 'غير محدد';
  }
}

export const RISK_LEVEL_TONES: Record<string, BadgeTone> = {
  مرتفع: 'danger',
  متوسط: 'warning',
  منخفض: 'success',
  'غير محدد': 'neutral',
};

export const ARABIC_MONTHS = [
  'يناير',
  'فبراير',
  'مارس',
  'أبريل',
  'مايو',
  'يونيو',
  'يوليو',
  'أغسطس',
  'سبتمبر',
  'أكتوبر',
  'نوفمبر',
  'ديسمبر',
];

export const ARABIC_WEEKDAYS = [
  'الأحد',
  'الاثنين',
  'الثلاثاء',
  'الأربعاء',
  'الخميس',
  'الجمعة',
  'السبت',
];
