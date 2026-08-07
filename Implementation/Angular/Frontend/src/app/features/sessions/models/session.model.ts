export enum SessionType {
  CourtSession = 1,
  ClientMeeting = 2,
  Consultation = 3,
  FollowUp = 4,
  Other = 5
}


export enum SessionStatus {
  Scheduled = 1,
  Completed = 2,
  Cancelled = 3,
  Postponed = 4
}


export interface CaseLookup {

  id: string;

  number: string;

  title: string;

}



export interface AddSessionRequest {

  caseId: string;

  number: string;

  title: string;

  type: SessionType;

  notes?: string;

  location?: string;

  status: SessionStatus;

  date: string;

  startAt: string;

  endAt: string;

}

export interface SessionCalendarResponse {

  id: string;

  title: string;

  date: string;

  startAt: string;

  endAt: string;

  type: SessionType;

  status: SessionStatus;

  caseId: string;

  caseNumber: string;

}

export interface SessionDetailsResponse {

  id: string;

  number: string;

  title: string;

  date: string;

  startAt: string;

  endAt: string;

  type: SessionType;

  status: SessionStatus;

  notes?: string;

  location?: string;


  caseId: string;

  caseNumber: string;

  caseTitle: string;

}