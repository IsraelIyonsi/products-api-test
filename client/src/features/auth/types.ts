import type { UserRole } from './roles';

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  expiresAt: string;
  username: string;
  role: UserRole;
}

export interface AuthSession {
  token: string;
  username: string;
  role: UserRole;
  expiresAt: string;
}
