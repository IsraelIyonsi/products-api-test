import type { ButtonHTMLAttributes } from 'react';

type ButtonVariant = 'primary' | 'secondary' | 'ghost';

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: ButtonVariant;
  loading?: boolean;
}

export function Button({ variant = 'primary', loading, children, disabled, ...rest }: ButtonProps) {
  return (
    <button
      type={rest.type ?? 'button'}
      {...rest}
      disabled={disabled || loading}
      className={`btn btn-${variant}${rest.className ? ` ${rest.className}` : ''}`}
    >
      {loading ? 'Working…' : children}
    </button>
  );
}
