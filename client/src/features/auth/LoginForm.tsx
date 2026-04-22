import { useState, type FormEvent } from 'react';
import { useAuth } from './AuthContext';
import { FormField } from '@/components/FormField';
import { Button } from '@/components/Button';
import { ErrorBanner } from '@/components/ErrorBanner';
import { ApiError, ResponseStatus } from '@/api/types';

export function LoginForm() {
  const { login, loading } = useAuth();
  const [username, setUsername] = useState('admin');
  const [password, setPassword] = useState('Admin#123');
  const [error, setError] = useState<ApiError | null>(null);

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      await login({ username, password });
    } catch (err) {
      setError(err instanceof ApiError ? err : new ApiError(ResponseStatus.ServerError, 'Unexpected error.'));
    }
  };

  return (
    <form onSubmit={submit} className="auth-form" aria-label="Sign in">
      <h1>Sign in</h1>
      <p className="auth-hint">
        Demo credentials — Admin: <code>admin / Admin#123</code> • Reader: <code>reader / Reader#123</code>
      </p>

      <ErrorBanner error={error} />

      <FormField
        label="Username"
        name="username"
        autoComplete="username"
        value={username}
        onChange={(e) => setUsername(e.target.value)}
        required
      />
      <FormField
        label="Password"
        name="password"
        type="password"
        autoComplete="current-password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        required
      />

      <Button type="submit" loading={loading}>Sign in</Button>
    </form>
  );
}
