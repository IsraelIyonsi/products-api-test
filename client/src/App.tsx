import { useMemo } from 'react';
import { ApiClient, createBrowserTokenStore } from '@/api/apiClient';
import { AuthProvider, useAuth } from '@/features/auth/AuthContext';
import { LoginForm } from '@/features/auth/LoginForm';
import { ProductsPage } from '@/features/products/ProductsPage';
import { Layout } from '@/components/Layout';

export function App() {
  const tokens = useMemo(() => createBrowserTokenStore(), []);
  const client = useMemo(() => new ApiClient(getBaseUrl(), tokens), [tokens]);

  return (
    <AuthProvider client={client} tokens={tokens}>
      <Layout>
        <AuthenticatedArea client={client} />
      </Layout>
    </AuthProvider>
  );
}

function AuthenticatedArea({ client }: { client: ApiClient }) {
  const { session } = useAuth();
  return session ? <ProductsPage client={client} /> : <LoginForm />;
}

function getBaseUrl(): string {
  const configured = import.meta.env.VITE_API_BASE_URL;
  if (!configured) {
    throw new Error('VITE_API_BASE_URL is not configured.');
  }
  return configured;
}
