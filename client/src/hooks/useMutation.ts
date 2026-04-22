import { useCallback, useState } from 'react';
import { ApiError, ResponseStatus } from '@/api/types';

export interface UseMutationState<TResult> {
  data: TResult | null;
  loading: boolean;
  error: ApiError | null;
}

export interface UseMutationResult<TInput, TResult> extends UseMutationState<TResult> {
  run: (input: TInput) => Promise<TResult | null>;
  reset: () => void;
}

export function useMutation<TInput, TResult>(
  mutator: (input: TInput) => Promise<TResult>,
): UseMutationResult<TInput, TResult> {
  const [state, setState] = useState<UseMutationState<TResult>>({ data: null, loading: false, error: null });

  const run = useCallback(
    async (input: TInput) => {
      setState({ data: null, loading: true, error: null });
      try {
        const data = await mutator(input);
        setState({ data, loading: false, error: null });
        return data;
      } catch (error) {
        const apiError = error instanceof ApiError ? error : new ApiError(ResponseStatus.ServerError, 'Unexpected error.');
        setState({ data: null, loading: false, error: apiError });
        return null;
      }
    },
    [mutator],
  );

  const reset = useCallback(() => setState({ data: null, loading: false, error: null }), []);

  return { ...state, run, reset };
}
