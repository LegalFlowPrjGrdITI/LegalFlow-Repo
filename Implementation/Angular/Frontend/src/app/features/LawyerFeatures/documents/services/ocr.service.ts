
import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class OcrService {
  private previewDataSubject = new BehaviorSubject<any>(null);
  currentPreviewData$ = this.previewDataSubject.asObservable();

  setPreviewData(data: any) {
    this.previewDataSubject.next(data);
  }
}