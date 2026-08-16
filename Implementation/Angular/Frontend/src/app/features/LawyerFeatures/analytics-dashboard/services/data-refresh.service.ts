import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class DataRefreshService {
  private readonly refresh$ = new Subject<void>();

  refreshSignal$ = this.refresh$.asObservable();

  trigger(): void {
    this.refresh$.next();
  }
}
