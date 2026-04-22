import type { InputHTMLAttributes, ReactNode } from 'react';

interface FormFieldProps extends InputHTMLAttributes<HTMLInputElement> {
  label: string;
  error?: string;
  hint?: ReactNode;
}

export function FormField({ label, id, error, hint, ...rest }: FormFieldProps) {
  const inputId = id ?? rest.name;
  return (
    <div className="form-field">
      <label htmlFor={inputId}>{label}</label>
      <input id={inputId} {...rest} aria-invalid={Boolean(error)} aria-describedby={hint ? `${inputId}-hint` : undefined} />
      {hint && <small id={`${inputId}-hint`} className="form-hint">{hint}</small>}
      {error && <small role="alert" className="form-error">{error}</small>}
    </div>
  );
}
