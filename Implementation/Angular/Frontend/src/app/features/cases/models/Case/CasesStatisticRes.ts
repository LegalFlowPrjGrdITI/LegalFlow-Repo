export interface CaseStatistic {
  status: number;
  count: number;
}

export interface CaseStatisticResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: CaseStatistic[];
}