import { useCallback, useEffect, useState } from 'react';
import { ApiError, ResponseStatus } from '@/api/types';

export interface UseApiState<T> {
  data: T | null;
  loading: boolean;
  error: ApiError | null;
}

export interface UseApiResult<T> extends UseApiState<T> {
  reload: () => Promise<void>;
}

export function useApi<T>(fetcher: () => Promise<T>, deps: ReadonlyArray<unknown> = []): UseApiResult<T> {
  const [state, setState] = useState<UseApiState<T>>({ data: null, loading: true, error: null });

  const run = useCallback(async () => {
    setState((prev) => ({ ...prev, loading: true, error: null }));
    try {
      const data = await fetcher();
      setState({ data, loading: false, error: null });
    } catch (error) {
      const apiError = error instanceof ApiError ? error : new ApiError(ResponseStatus.ServerError, 'Unexpected error.');
      setState({ data: null, loading: false, error: apiError });
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, deps);

  useEffect(() => {
    void run();
  }, [run]);

  return { ...state, reload: run };
}
