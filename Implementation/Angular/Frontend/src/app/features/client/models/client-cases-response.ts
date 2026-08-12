import { ClientCase } from "./clientcases";

export interface ClientCasesResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: {
    data: ClientCase[];
    currentPage: number;
    totalPages: number;
    totalCount: number;
    meta: any;
    pageSize: number;
    hasPreviousPage: boolean;
    hasNextPage: boolean;
    messages: string[];
    succeeded: boolean;
  };
}
