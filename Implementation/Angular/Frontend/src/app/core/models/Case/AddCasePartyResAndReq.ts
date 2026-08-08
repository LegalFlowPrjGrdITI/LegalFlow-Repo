export interface CaseParty {
  name: string;
  role: string;
}

export interface AddCasePartyRequest {
  caseId: string;
  parties: CaseParty[];
}

export interface AddCasePartyResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}



//get case parties by case id response interface

export interface CasePartyDto {
  id: string;
  name: string;
  role: string;
}

export interface CasePartyListResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: CasePartyDto[];
}

export interface EditCasePartyRequest {
  id: string;
  name: string;
  role: string;
}

export interface EditCasePartyResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}

export interface DeleteCasePartyResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}