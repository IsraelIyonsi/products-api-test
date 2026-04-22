import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { ApiClient, type TokenStore } from '@/api/apiClient';
import { Endpoints } from '@/api/endpoints';
import { HTTP } from '@/api/http';
import { UserRole } from './roles';
import type { AuthSession, LoginRequest, LoginResponse } from './types';

const SESSION_STORAGE_KEY = HTTP.storageKeys.session;

interface AuthContextValue {
  session: AuthSession | null;
  loading: boolean;
  login: (credentials: LoginRequest) => Promise<AuthSession>;
  logout: () => void;
  isAdmin: boolean;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

interface AuthProviderProps {
  client: ApiClient;
  tokens: TokenStore;
  children: ReactNode;
}

export function AuthProvider({ client, tokens, children }: AuthProviderProps) {
  const [session, setSession] = useState<AuthSession | null>(() => loadStoredSession());
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (session) {
      tokens.set(session.token);
    } else {
      tokens.set(null);
    }
  }, [session, tokens]);

  const login = useCallback(
    async (credentials: LoginRequest) => {
      setLoading(true);
      try {
        const response = await client.post<LoginResponse, LoginRequest>(Endpoints.auth.login, credentials);
        const next: AuthSession = {
          token: response.accessToken,
          username: response.username,
          role: response.role,
          expiresAt: response.expiresAt,
        };
        setSession(next);
        persistSession(next);
        return next;
      } finally {
        setLoading(false);
      }
    },
    [client],
  );

  const logout = useCallback(() => {
    setSession(null);
    window.localStorage.removeItem(SESSION_STORAGE_KEY);
  }, []);

  const value = useMemo<AuthContextValue>(
    () => ({
      session,
      loading,
      login,
      logout,
      isAdmin: session?.role === UserRole.Admin,
    }),
    [session, loading, login, logout],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error('useAuth must be used within AuthProvider.');
  }
  return ctx;
}

function loadStoredSession(): AuthSession | null {
  try {
    const raw = window.localStorage.getItem(SESSION_STORAGE_KEY);
    if (!raw) return null;
    const parsed = JSON.parse(raw) as AuthSession;
    if (new Date(parsed.expiresAt).getTime() <= Date.now()) {
      window.localStorage.removeItem(SESSION_STORAGE_KEY);
      return null;
    }
    return parsed;
  } catch {
    return null;
  }
}

function persistSession(session: AuthSession) {
  window.localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(session));
}
