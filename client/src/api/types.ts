export enum ResponseStatus {
  Success = 'Success',
  Created = 'Created',
  ValidationError = 'ValidationError',
  NotFound = 'NotFound',
  Unauthorized = 'Unauthorized',
  Forbidden = 'Forbidden',
  Conflict = 'Conflict',
  ServerError = 'ServerError',
}

export enum ErrorCode {
  None = 'None',
  ValidationFailed = 'ValidationFailed',
  InvalidCredentials = 'InvalidCredentials',
  ResourceNotFound = 'ResourceNotFound',
  Unexpected = 'Unexpected',
}

export interface BaseResponse<T> {
  success: boolean;
  status: ResponseStatus;
  data: T | null;
  message: string | null;
  errorCode: ErrorCode;
  errors: string[];
}

export class ApiError extends Error {
  constructor(
    public readonly status: ResponseStatus,
    message: string,
    public readonly errors: string[] = [],
    public readonly httpStatus?: number,
  ) {
    super(message);
    this.name = 'ApiError';
  }

  static fromResponse<T>(response: BaseResponse<T>, httpStatus?: number): ApiError {
    return new ApiError(
      response.status,
      response.message ?? 'Request failed.',
      response.errors,
      httpStatus,
    );
  }
}
