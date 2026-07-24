import { Injectable } from '@angular/core';
import { JwtService } from '../../features/auth/services/Decode.service';

@Injectable({
  providedIn: 'root'
})
export class CurrentUserService {

  constructor(private jwt: JwtService) {}

  get name(): string {
    return this.jwt.getUserName() ?? '';
  }

  get email(): string {
    return this.jwt.getEmail() ?? '';
  }

  get role(): string {
    return this.jwt.getRole() ?? '';
  }

  get phone(): string {
    return this.jwt.getPhoneNumber() ?? '';
  }

  get id(): string {
    return this.jwt.getUserId() ?? '';
  }

  get firstLetter(): string {
    return this.name.charAt(0).toUpperCase();
  }

}