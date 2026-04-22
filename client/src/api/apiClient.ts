import axios, { AxiosError, type AxiosInstance, type AxiosRequestConfig } from 'axios';
import { ApiError, type BaseResponse, ResponseStatus } from './types';
import { HTTP } from './http';

const DEFAULT_TIMEOUT_MS = 15_000;

export interface TokenStore {
  get(): string | null;
  set(token: string | null): void;
}

export class ApiClient {
  private readonly instance: AxiosInstance;

  constructor(baseUrl: string, private readonly tokens: TokenStore, timeoutMs: number = DEFAULT_TIMEOUT_MS) {
    this.instance = axios.create({
      baseURL: baseUrl,
      timeout: timeoutMs,
      headers: { [HTTP.headers.ContentType]: HTTP.contentType.json },
    });

    this.instance.interceptors.request.use((config) => {
      const token = this.tokens.get();
      if (token) {
        config.headers.set(HTTP.headers.Authorization, `${HTTP.scheme.bearer} ${token}`);
      }
      return config;
    });
  }

  get<T>(path: string, config?: AxiosRequestConfig): Promise<T> {
    return this.send<T>(() => this.instance.get<BaseResponse<T>>(path, config));
  }

  post<TResponse, TBody = unknown>(path: string, body?: TBody, config?: AxiosRequestConfig): Promise<TResponse> {
    return this.send<TResponse>(() => this.instance.post<BaseResponse<TResponse>>(path, body, config));
  }

  put<TResponse, TBody = unknown>(path: string, body?: TBody, config?: AxiosRequestConfig): Promise<TResponse> {
    return this.send<TResponse>(() => this.instance.put<BaseResponse<TResponse>>(path, body, config));
  }

  delete<T>(path: string, config?: AxiosRequestConfig): Promise<T> {
    return this.send<T>(() => this.instance.delete<BaseResponse<T>>(path, config));
  }

  private async send<T>(request: () => Promise<{ data: BaseResponse<T>; status: number }>): Promise<T> {
    try {
      const result = await request();
      return this.unwrap<T>(result.data, result.status);
    } catch (error) {
      throw this.toApiError(error);
    }
  }

  private unwrap<T>(payload: BaseResponse<T>, httpStatus: number): T {
    if (!payload.success) {
      throw ApiError.fromResponse(payload, httpStatus);
    }
    if (payload.data === null || payload.data === undefined) {
      throw new ApiError(ResponseStatus.ServerError, 'Response payload is empty.', [], httpStatus);
    }
    return payload.data;
  }

  private toApiError(error: unknown): ApiError {
    if (error instanceof ApiError) return error;

    if (error instanceof AxiosError) {
      const envelope = error.response?.data as BaseResponse<unknown> | undefined;
      if (envelope && typeof envelope === 'object' && 'status' in envelope) {
        return ApiError.fromResponse(envelope, error.response?.status);
      }
      return new ApiError(
        ResponseStatus.ServerError,
        error.message || 'Network error.',
        [],
        error.response?.status,
      );
    }

    return new ApiError(ResponseStatus.ServerError, 'Unexpected error.');
  }
}

export function createInMemoryTokenStore(initial: string | null = null): TokenStore {
  let current = initial;
  return {
    get: () => current,
    set: (token) => {
      current = token;
    },
  };
}

export function createBrowserTokenStore(): TokenStore {
  const key = HTTP.storageKeys.token;
  return {
    get: () => window.localStorage.getItem(key),
    set: (token) => {
      if (token === null) {
        window.localStorage.removeItem(key);
      } else {
        window.localStorage.setItem(key, token);
      }
    },
  };
}
