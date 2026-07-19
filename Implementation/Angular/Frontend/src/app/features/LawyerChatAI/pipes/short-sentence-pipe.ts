import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortSentence',
  standalone: true,
})
export class ShortSentencePipe implements PipeTransform {
  transform(
    value: string | null | undefined,
    maxLength: number = 50,
    suffix: string = '...',
  ): string {
    if (!value) return '';

    const text = value.trim();

    if (text.length <= maxLength) {
      return text;
    }

    return text.substring(0, maxLength).trimEnd() + suffix;
  }
}
