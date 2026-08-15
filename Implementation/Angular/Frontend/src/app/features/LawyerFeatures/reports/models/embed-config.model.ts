export interface EmbedConfig {
  reportId: string;
  embedUrl: string;
  embedToken: string;
  expiration: string;
  datasetId: string;
}

export interface ApiResponse<T> {
  statusCode: number;
  meta: unknown;
  succeeded: boolean;
  message: string;
  errors: string[] | null;
  errorsBag: Record<string, string[]> | null;
  data: T;
}

export type EmbedConfigResponse = ApiResponse<EmbedConfig>;
