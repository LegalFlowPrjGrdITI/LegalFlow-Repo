import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
//plain in-memory, nothing persisted:
export class TokenStorageService {
  private accessToken: string | null = null;

  set(token: string) {
    this.accessToken = token;
  }
  get(): string | null {
    return this.accessToken;
  }
  clear() {
    this.accessToken = null;
  }
}
