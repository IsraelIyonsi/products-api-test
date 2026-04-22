import { useMemo, useState } from 'react';
import { useApi } from '@/hooks/useApi';
import { useMutation } from '@/hooks/useMutation';
import { useAuth } from '@/features/auth/AuthContext';
import { ErrorBanner } from '@/components/ErrorBanner';
import { ColourFilter } from './ColourFilter';
import { ProductList } from './ProductList';
import { ProductForm } from './ProductForm';
import { ProductsService } from './productsService';
import type { ApiClient } from '@/api/apiClient';
import type { CreateProductDto, Product } from './types';

interface ProductsPageProps {
  client: ApiClient;
}

export function ProductsPage({ client }: ProductsPageProps) {
  const { isAdmin } = useAuth();
  const service = useMemo(() => new ProductsService(client), [client]);

  const [colourInput, setColourInput] = useState('');
  const [appliedColour, setAppliedColour] = useState<string | undefined>(undefined);

  const productsQuery = useApi<Product[]>(
    () => service.getAll(appliedColour ? { colour: appliedColour } : {}),
    [appliedColour],
  );

  const createMutation = useMutation<CreateProductDto, Product>((dto) => service.create(dto));

  const handleCreate = async (dto: CreateProductDto) => {
    const created = await createMutation.run(dto);
    if (created) {
      await productsQuery.reload();
    }
  };

  const applyFilter = () => setAppliedColour(colourInput.trim() || undefined);
  const clearFilter = () => {
    setColourInput('');
    setAppliedColour(undefined);
  };

  return (
    <section className="products-page">
      <div className="products-toolbar">
        <ColourFilter value={colourInput} onChange={setColourInput} onApply={applyFilter} onClear={clearFilter} />
      </div>

      <ErrorBanner error={productsQuery.error} />
      <ErrorBanner error={createMutation.error} />

      {productsQuery.loading ? (
        <p>Loading products…</p>
      ) : (
        <ProductList products={productsQuery.data ?? []} />
      )}

      {isAdmin && <ProductForm onSubmit={handleCreate} submitting={createMutation.loading} />}
      {!isAdmin && <p className="hint">Sign in as <code>admin</code> to create products.</p>}
    </section>
  );
}
