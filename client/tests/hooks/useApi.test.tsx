import { act, renderHook, waitFor } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import { useApi } from '@/hooks/useApi';
import { ApiError, ResponseStatus } from '@/api/types';

describe('useApi', () => {
  it('loads data and exposes it', async () => {
    const fetcher = vi.fn().mockResolvedValue({ id: 1 });

    const { result } = renderHook(() => useApi(fetcher, []));

    expect(result.current.loading).toBe(true);
    await waitFor(() => expect(result.current.loading).toBe(false));
    expect(result.current.data).toEqual({ id: 1 });
    expect(result.current.error).toBeNull();
  });

  it('surfaces ApiError when the fetcher rejects', async () => {
    const error = new ApiError(ResponseStatus.NotFound, 'Not found');
    const fetcher = vi.fn().mockRejectedValue(error);

    const { result } = renderHook(() => useApi(fetcher, []));

    await waitFor(() => expect(result.current.loading).toBe(false));
    expect(result.current.error).toBe(error);
    expect(result.current.data).toBeNull();
  });

  it('reload re-invokes the fetcher', async () => {
    const fetcher = vi
      .fn()
      .mockResolvedValueOnce({ n: 1 })
      .mockResolvedValueOnce({ n: 2 });

    const { result } = renderHook(() => useApi(fetcher, []));

    await waitFor(() => expect(result.current.data).toEqual({ n: 1 }));

    await act(async () => {
      await result.current.reload();
    });

    expect(result.current.data).toEqual({ n: 2 });
    expect(fetcher).toHaveBeenCalledTimes(2);
  });
});
