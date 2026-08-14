import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'fixArabicText',
  standalone: true,
})
export class FixArabicTextPipe implements PipeTransform {
  transform(value: string | undefined | null): string {
    if (!value) return '';

    return (
      value
        // إزالة المسافات بين "ا" و "يجار" لتصبح "إيجار" أو "اليجار"
        .replace(/\bا\s+يجار\b/g, 'إيجار')
        .replace(/\bوا\s+نهاء\b/g, 'وإنهاء')
        .replace(/\bا\s+ل/g, 'ال') // دمج الألف واللام المنفصلين
        .replace(/\s+/g, ' ')
        .trim()
    );
  }
}
