export interface ClientProfile {
  id: string;
  name: string;
  email: string | null;
  phoneNumber: string | null;
  nationalId: string;
  address: string | null;
  city: string | null;
  dateOfBirth: string | null;
  gender: string | null;
  occupation: string | null;
  employer: string | null;
  maritalStatus: string | null;
  notes: string | null;
  preferredContact: string | null;
  status: number;
  emailConfirmed: boolean;
  imageUrl: string | null;
  createdAt: string;
}

export interface UpdateClientProfilePayload {
  name: string;
  nationalId: string | null;
  email: string | null;
  phone: string | null;
  address: string | null;
  city: string | null;
  dateOfBirth: string | null;
  gender: string | null;
  occupation: string | null;
  employer: string | null;
  maritalStatus: string | null;
  preferredContact: string | null;
  notes: string | null;
  imageUrl: string | null;
}

export interface ChangeClientPasswordPayload {
  currentPassword: string;
  newPassword: string;
  confirmPassword: string;
}
