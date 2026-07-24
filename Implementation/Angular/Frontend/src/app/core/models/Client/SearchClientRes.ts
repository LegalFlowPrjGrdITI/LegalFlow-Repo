
import { ClientResponseData } from './AddClientReqAndResp';
export interface SearchClientResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: ClientResponseData[];
}