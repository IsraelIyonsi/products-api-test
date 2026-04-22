import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { setupServer } from 'msw/node';
import { http, HttpResponse } from 'msw';
import { ApiClient, createInMemoryTokenStore } from '@/api/apiClient';
import { AuthProvider } from '@/features/auth/AuthContext';
import { LoginForm } from '@/features/auth/LoginForm';
import { ResponseStatus } from '@/api/types';

const BASE_URL = 'http://test.local';

const server = setupServer();

beforeEach(() => server.listen({ onUnhandledRequest: 'error' }));
afterEach(() => {
  server.resetHandlers();
  server.close();
  window.localStorage.clear();
});

function renderWithAuth() {
  const tokens = createInMemoryTokenStore();
  const client = new ApiClient(BASE_URL, tokens);
  return render(
    <AuthProvider client={client} tokens={tokens}>
      <LoginForm />
    </AuthProvider>,
  );
}

describe('LoginForm', () => {
  it('submits credentials and stores a session on success', async () => {
    server.use(
      http.post(`${BASE_URL}/api/auth/login`, () =>
        HttpResponse.json({
          success: true,
          status: ResponseStatus.Success,
          data: {
            accessToken: 'jwt-abc',
            expiresAt: new Date(Date.now() + 60_000).toISOString(),
            username: 'admin',
            role: 'Admin',
          },
          message: null,
          errors: [],
        }),
      ),
    );

    renderWithAuth();

    await userEvent.click(screen.getByRole('button', { name: /sign in/i }));

    await waitFor(() => {
      const raw = window.localStorage.getItem('products.session');
      expect(raw).not.toBeNull();
    });
  });

  it('shows an error banner on invalid credentials', async () => {
    server.use(
      http.post(`${BASE_URL}/api/auth/login`, () =>
        HttpResponse.json(
          {
            success: false,
            status: ResponseStatus.Unauthorized,
            data: null,
            message: 'Invalid username or password.',
            errors: [],
          },
          { status: 401 },
        ),
      ),
    );

    renderWithAuth();

    await userEvent.click(screen.getByRole('button', { name: /sign in/i }));

    expect(await screen.findByRole('alert')).toHaveTextContent(/invalid username or password/i);
  });
});
