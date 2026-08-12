export interface SettingsTab {
  id: string;
  label: string;
  icon: string;
}

export interface SettingsModel {
  fullName: string;
  email: string;
  phone: string;
  licenseNumber: string;
  specialty: string;
  yearsOfExperience: string;
  governorate: string;
  bio: string;
  officeName: string;
  address: string;
  officePhone: string;
}

export interface ApiResponse<T> {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: T;
}
