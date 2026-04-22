import type { ReactNode } from 'react';
import { useAuth } from '@/features/auth/AuthContext';
import { Button } from './Button';

interface LayoutProps {
  children: ReactNode;
}

export function Layout({ children }: LayoutProps) {
  const { session, logout } = useAuth();

  return (
    <div className="app-shell">
      <header className="app-header">
        <div className="app-header-brand">Products</div>
        {session && (
          <div className="app-header-session">
            <span>
              {session.username} <em>({session.role})</em>
            </span>
            <Button variant="ghost" onClick={logout}>Sign out</Button>
          </div>
        )}
      </header>
      <main className="app-main">{children}</main>
    </div>
  );
}
