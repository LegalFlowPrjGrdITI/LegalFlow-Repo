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