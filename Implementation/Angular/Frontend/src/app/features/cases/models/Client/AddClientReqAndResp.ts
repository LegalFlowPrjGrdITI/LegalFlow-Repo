export interface AddClientRequest {
  name: string;
  nationalId: string;
  phone: string;
  email: string;
  address: string;
  city: string;
  dateOfBirth: string;
  gender: string;
  occupation: string;
  employer: string;
  maritalStatus: string;
  notes: string;
  sendInvite: boolean;
}

export interface ClientResponseData {
  id: string;
  name: string;
  email: string;
  phoneNumber: string;
  nationalId: string;
  address: string;
  city: string;
  dateOfBirth: string;
  gender: string;
  occupation: string;
  employer: string;
  maritalStatus: string;
  notes: string;
  preferredContact: string | null;
  status: number;
  createdByUserId: string;
  createdAt: string;
}

export interface AddClientResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: ClientResponseData;
}
