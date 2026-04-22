import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { setupServer } from 'msw/node';
import { http, HttpResponse } from 'msw';
import { ApiClient, createInMemoryTokenStore } from '@/api/apiClient';
import { ApiError, ResponseStatus } from '@/api/types';

const BASE_URL = 'http://test.local';

const server = setupServer();

beforeEach(() => server.listen({ onUnhandledRequest: 'error' }));
afterEach(() => {
  server.resetHandlers();
  server.close();
});

describe('ApiClient', () => {
  it('unwraps a successful BaseResponse<T>', async () => {
    server.use(
      http.get(`${BASE_URL}/widgets`, () =>
        HttpResponse.json({ success: true, status: ResponseStatus.Success, data: [{ id: 1 }], message: null, errors: [] }),
      ),
    );

    const client = new ApiClient(BASE_URL, createInMemoryTokenStore());

    const result = await client.get<Array<{ id: number }>>('/widgets');

    expect(result).toEqual([{ id: 1 }]);
  });

  it('throws an ApiError with errors for validation failures', async () => {
    server.use(
      http.post(`${BASE_URL}/widgets`, () =>
        HttpResponse.json(
          {
            success: false,
            status: ResponseStatus.ValidationError,
            data: null,
            message: 'Validation failed.',
            errors: ['Name is required.'],
          },
          { status: 400 },
        ),
      ),
    );

    const client = new ApiClient(BASE_URL, createInMemoryTokenStore());

    await expect(client.post('/widgets', { name: '' })).rejects.toMatchObject({
      name: 'ApiError',
      status: ResponseStatus.ValidationError,
      errors: ['Name is required.'],
    });
  });

  it('attaches bearer token from token store on every request', async () => {
    let capturedAuth: string | null = null;
    server.use(
      http.get(`${BASE_URL}/widgets`, ({ request }) => {
        capturedAuth = request.headers.get('Authorization');
        return HttpResponse.json({ success: true, status: ResponseStatus.Success, data: [], message: null, errors: [] });
      }),
    );

    const tokens = createInMemoryTokenStore('token-abc');
    const client = new ApiClient(BASE_URL, tokens);

    await client.get('/widgets');

    expect(capturedAuth).toBe('Bearer token-abc');
  });

  it('omits Authorization header when no token is set', async () => {
    let capturedAuth: string | null = 'placeholder';
    server.use(
      http.get(`${BASE_URL}/widgets`, ({ request }) => {
        capturedAuth = request.headers.get('Authorization');
        return HttpResponse.json({ success: true, status: ResponseStatus.Success, data: [], message: null, errors: [] });
      }),
    );

    const client = new ApiClient(BASE_URL, createInMemoryTokenStore(null));

    await client.get('/widgets');

    expect(capturedAuth).toBeNull();
  });

  it('wraps network errors as ApiError.ServerError', async () => {
    server.use(http.get(`${BASE_URL}/widgets`, () => HttpResponse.error()));

    const client = new ApiClient(BASE_URL, createInMemoryTokenStore());

    await expect(client.get('/widgets')).rejects.toBeInstanceOf(ApiError);
  });
});
