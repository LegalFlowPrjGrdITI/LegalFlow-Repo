export interface RegisterDto {
  displayName: string;
  email: string;
  phoneNumber: string;
  password: string;
  confirmPassword: string;
  role: string;
  acceptTerms: boolean;
}